using Stripe;

[Route("stripe/webhook")]
[ApiController]
public class StripeWebhookController(
    IOptions<StripeSettings> stripeOptions,
    IOrderService orderService,
    IOrderRepo orderRepo,
    IProductRepo productRepo
    ) : ControllerBase
{
    private readonly StripeSettings _stripeOptions = stripeOptions.Value;
    private readonly IOrderService _orderService = orderService;
    private readonly IOrderRepo _orderRepo = orderRepo;
    private readonly IProductRepo _productRepo = productRepo;

    [HttpPost]
    public async Task<IActionResult> Index()
    {
        var json = await new StreamReader(Request.Body).ReadToEndAsync();
        var signatureHeader = Request.Headers["Stripe-Signature"];

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json, signatureHeader, _stripeOptions.WebhookSecret);

            switch (stripeEvent.Type)
            {
                case EventTypes.CheckoutSessionCompleted:
                    await HandleCheckoutSessionCompleted(stripeEvent);
                    break;

                case EventTypes.CheckoutSessionExpired:
                    await HandleCheckoutSessionExpired(stripeEvent);
                    break;
            }
            return Ok();
        }
        catch (StripeException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    private async Task HandleCheckoutSessionCompleted(Event stripeEvent)
    {
        if (stripeEvent.Data.Object is Session completedSession &&
            string.Equals(completedSession.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(completedSession.ClientReferenceId, out var completedOrderId))
        {
            var order = await _orderRepo.GetByIdAsync(completedOrderId);
            if (order is null) return;

            foreach(var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                product!.UnitsInStock -= item.Quantity;
            }

            order.PaymentStatus = ECommerce.Enums.PaymentStatus.PaymentReceived;
            order.OrderStatus = ECommerce.Enums.OrderStatus.Processing;
            await _orderRepo.SaveChangesAsync();
        }
    }

    private async Task HandleCheckoutSessionExpired(Event stripeEvent)
    {
        if (stripeEvent.Data.Object is Session expiredSession &&
            int.TryParse(expiredSession.ClientReferenceId, out var expiredOrderId))
        {
            var order = await _orderRepo.GetByIdAsync(expiredOrderId);

            if (order is not null)
                await _orderService.CancelledAsync(expiredOrderId, default);
        }
    }
}

/* 
	stripe listen --forward-to localhost:5115/webhook --events checkout.session.completed,checkout.session.expired
*/
