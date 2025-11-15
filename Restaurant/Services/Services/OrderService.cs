using ECommerce.Contracts.Order;
using Microsoft.Extensions.Caching.Hybrid;

namespace ECommerce.Services.Services;

public class OrderService(
    IOrderRepo orderRepo,
    UserManager<ApplicationUser> userManager,
    IProductRepo productRepo,
    ICartService cartService,
    ICartRepo cartRepo,
    IProductService productService,
    HybridCache hybridCache
    ) : IOrderService
{
    private readonly IOrderRepo _orderRepo = orderRepo;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IProductRepo _productRepo = productRepo;
    private readonly ICartService _cartService = cartService;
    private readonly ICartRepo _cartRepo = cartRepo;
    private readonly IProductService _productService = productService;
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly string _prefixCache = "order";
    public async Task<Result> CreateOrderAsync(string userId, OrderRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure(UserErrors.NotFound);

        var cart = (await _cartService.GetAsync(userId, cancellationToken)).Value;

        if (cart.CartItems.Count() == 0)
            return Result.Failure(CartErrors.EmptyCart);

        decimal total = 0;
        List<OrderItem> items = [];

        foreach (var item in cart.CartItems)
        {
            var product = await _productRepo.GetByIdAsync(item.Product.Id, cancellationToken);
            if (product is null || product.UnitsInStock < item.Quantity)
                return Result.Failure(CartErrors.itemNotFound with { Description = $"this quantity of {item.Product.Name} is not available" });

            total += item.Quantity * product.Price;

            items.Add(new OrderItem
            {
                Quantity = item.Quantity,
                ProductId = product.Id,
                UnitPrice = product.Price,
                ImageUrl = product.ImageUrl!,
                ProductName = product.Name,
            });
        }
        var order = new Order
        {
            UserId = userId,
            Address = request.ShippingAddress.Adapt<ShippingAddress>(),
            PaymentMethod = request.PaymentMethod,
            TotalAmount = total,
            Items = items,
        };
        await _orderRepo.AddAsync(order);
        await _cartRepo.RemoveCartAsync(cart.Id, cancellationToken);
        await _orderRepo.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<OrderResponse>> GetOrderAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var response = await _orderRepo.GetByIdAsync(orderId, cancellationToken);

        if (response == null)
            return Result.Failure<OrderResponse>(OrderErrors.OrderNotFound);

        string cacheKey = $"{_prefixCache}:{orderId}";
        var result = await _hybridCache.GetOrCreateAsync(
            cacheKey,
            entry => new ValueTask<OrderResponse>(response.Adapt<OrderResponse>()),
            cancellationToken: cancellationToken
        );

        return Result.Success(result);
    }

    public async Task<Result> CancelledAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepo.GetByIdAsync(orderId, cancellationToken);

        if (order is null)
            return Result.Failure(OrderErrors.OrderNotFound);

        if(!order.IsCancellable)
            return Result.Failure(OrderErrors.NotAllowedToCancel);

        order.OrderStatus = Enums.OrderStatus.Cancelled;
        order.PaymentStatus = Enums.PaymentStatus.PaymentFailed;

        await _orderRepo.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task ClearCancelledOrdersAsync()
    {
        var orders = await _orderRepo.GetCancelledOrdersAsync();
        foreach(var order in orders)
        {
            string cacheKey = $"{_prefixCache}:{order.Id}";
            await _hybridCache.RemoveAsync(cacheKey);

            await _orderRepo.RemoveOrderAsync(order);
        }
    }
}
