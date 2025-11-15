using Stripe;
namespace ECommerce.Services.Services;

public class CheckOutService(
    IOrderRepo orderRepo,
    UserManager<ApplicationUser> userManager,
    IOptions<StripeSettings> stripeOptions,
    IOrderService orderService,
    IConfiguration config
) : ICheckOutService
{
    private readonly StripeSettings _stripe = stripeOptions.Value;
    private readonly IOrderRepo _orderRepo = orderRepo;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IOrderService _orderService = orderService;
    private readonly IConfiguration _config = config;

    public async Task<Result<string>> CheckOutAsync(string userId, int orderId, CancellationToken cancellationToken = default)
    {
        StripeConfiguration.ApiKey = _stripe.SecretKey;

        var order = await _orderRepo.GetByIdAsync(orderId, cancellationToken);

        if (order is null)
            return Result.Failure<string>(OrderErrors.OrderNotFound);

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Result.Failure<string>(UserErrors.NotFound);

        var clientUrl = _config["ClientUrl"];

        if (order.PaymentMethod == Enums.PaymentMethod.Cash)
        {
            order.OrderStatus = Enums.OrderStatus.Processing;
            await _orderRepo.UpdateAsync(order, cancellationToken);
            return Result.Success($"{clientUrl}/{_stripe.SuccessRoute}");
        }

        if (order.OrderStatus != Enums.OrderStatus.Pending)
            return Result.Failure<string>(OrderErrors.Processed);

        if (!string.IsNullOrEmpty(order.CheckOutSessionId))
        {
            var result = await RetrieveCheckOutSessionAsync(orderId, cancellationToken);
            if (result.IsSuccess) return Result.Success(result.Value);
            else return Result.Failure<string>(result.Error);
        }

        var lineItems = order.Items.Select(item => new SessionLineItemOptions
        {
            PriceData = new()
            {
                Currency = "usd",
                UnitAmount = Convert.ToInt64(Math.Round(item.UnitPrice * 100m)),
                ProductData = new() { Name = item.ProductName }
            },
            Quantity = item.Quantity
        }).ToList();

        var sessionOptions = new SessionCreateOptions
        {
            SuccessUrl = $"{clientUrl}/{_stripe.SuccessRoute}",
            CancelUrl = $"{clientUrl}/{_stripe.CancelRoute}",
            PaymentMethodTypes = new List<string> { "card" },
            Mode = "payment",
            LineItems = lineItems,
            ClientReferenceId = order.Id.ToString(),
            CustomerEmail = user.Email
        };
        try
        {
            var service = new SessionService();
            var session = await service.CreateAsync(sessionOptions);

            order.CheckOutSessionId = session.Id;
            order.PaymentStatus = Enums.PaymentStatus.AwaitingPayment;
            await _orderRepo.UpdateAsync(order, cancellationToken);

            return Result.Success(session.Url);
        }
        catch (StripeException ex)
        {
            return Result.Failure<string>(new Error("Stripe", ex.Message, Convert.ToInt32(ex.HttpStatusCode)));
        }
    }

    public async Task<Result<string>> RetrieveCheckOutSessionAsync(int orderId, CancellationToken cancellationToken = default)
    {
        StripeConfiguration.ApiKey = _stripe.SecretKey;

        var order = await _orderRepo.GetByIdAsync(orderId, cancellationToken);

        if (order is null)
            return Result.Failure<string>(OrderErrors.OrderNotFound);

        if (string.IsNullOrEmpty(order.CheckOutSessionId))
            return Result.Failure<string>(CheckOutErrors.NotFound);

        var service = new SessionService();
        var session = await service.GetAsync(order.CheckOutSessionId);

        if (session is null)
            return Result.Failure<string>(CheckOutErrors.NotFound);

        if (session.Status == "expired")
        {
            await _orderService.CancelledAsync(orderId, cancellationToken);
            return Result.Failure<string>(CheckOutErrors.Expired);
        }

        if (session.PaymentStatus == "paid")
            return Result.Failure<string>(CheckOutErrors.alreadyPaid);

        return Result.Success(session.Url);

    }

    public async Task<Result> ExpireCheckOutSessionAsync(string sessionId)
    {
        StripeConfiguration.ApiKey = _stripe.SecretKey;

        try
        {
            var service = new SessionService();
            await service.ExpireAsync(sessionId);
            return Result.Success();
        }
        catch (StripeException ex)
        {
            return Result.Failure(new Error(
                "CheckOut.Expire",
                $"Failed to expire session: {ex.Message}",
                Convert.ToInt32(ex.HttpStatusCode)));
        }
    }
}
