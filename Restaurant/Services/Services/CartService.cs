using Microsoft.Extensions.Caching.Hybrid;

namespace ECommerce.Services.Services;

public class CartService(
    ICartRepo cartRepo,
    IProductRepo productRepo,
    UserManager<ApplicationUser> userManager,
    HybridCache hybridCache
    ) : ICartService
{
    private readonly ICartRepo _cartRepo = cartRepo;
    private readonly IProductRepo _productRepo = productRepo;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly string _prefixCache = "cart";

    public async Task RemoveCartAsync(int cartId, CancellationToken cancellationToken = default)
        => await _cartRepo.RemoveCartAsync(cartId, cancellationToken);
    public async Task CleanUpAsync()
    {
        var carts = await _cartRepo.GetAll();

        foreach (var cart in carts)
        {
            if (cart.Items.Count == 0 || cart.LastUpdate < DateTime.UtcNow.AddDays(-7))
            {
                await _cartRepo.RemoveCartAsync(cart.Id);
            }
        }
    }
    public async Task<Result> AddItemAsync(string userId, CartItemRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _productRepo.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null) return Result.Failure(ProductErrors.NotAvailable);

        var cart = await _cartRepo.GetByUserIdAsync(userId, cancellationToken);

        var existingItem = await _cartRepo.GetItemAsync(cart!.Id, product.Id, cancellationToken);
        if (existingItem is not null)
        {
            if (existingItem.Quantity + 1 > product.UnitsInStock)
                return Result.Failure(ProductErrors.NotAvailable);
            existingItem.Quantity++;
            await _cartRepo.UpdateItemAsync(existingItem, cancellationToken);
        }
        else
        {
            var newItem = new CartItem
            {
                ProductId = request.ProductId,
                Quantity = 1
            };
            await _cartRepo.AddItemAsync(newItem, cancellationToken);
        }
        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey, cancellationToken);
        return Result.Success();
    }
    public async Task<Result<CartResponse>> GetAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure<CartResponse>(UserErrors.NotFound);

        string cacheKey = $"{_prefixCache}:{userId}";

        var result = await _hybridCache.GetOrCreateAsync(
            cacheKey,
            async cacheEntry =>
            {
                var cart = await _cartRepo.GetByUserIdAsync(userId, cancellationToken);


                var items = cart!.Items.Select(x => new CartItemResponse(
                    Id: x.Id,
                    Quantity: x.Quantity,
                    SubTotal: x.Quantity * x.Product.Price,
                    Product: x.Product.Adapt<ProductResponse>()
                 )).ToList();

                decimal totalPrice = items.Sum(x => x.SubTotal);
                return new CartResponse(cart.Id, totalPrice, items);
            });

        return Result.Success(result);
    }
    public async Task<Result> UpdateQuantityAsync(string userId, int itemId, UpdateQuantityRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure<CartResponse>(UserErrors.NotFound);

        var item = await _cartRepo.GetItemByIdAsync(itemId, cancellationToken);

        if (item is null) return Result.Failure(ProductErrors.itemNotFound);

        if (!item.Product.IsAvailable) return Result.Failure(ProductErrors.NotAvailable);

        item.Quantity = Math.Min(request.Quantity, item.Product.UnitsInStock);
        await _cartRepo.UpdateItemAsync(item, cancellationToken);

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey , cancellationToken);

        return Result.Success();
    }
    public async Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure<CartResponse>(UserErrors.NotFound);

        var item = await _cartRepo.GetItemByIdAsync(itemId, cancellationToken);
        if (item is null) return Result.Failure(ProductErrors.itemNotFound);

        await _cartRepo.RemoveItemAsync(item, cancellationToken);

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey, cancellationToken);

        return Result.Success();
    }
}
