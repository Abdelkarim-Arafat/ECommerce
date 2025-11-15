namespace ECommerce.Services.Interfaces;

public interface ICartService
{
    Task RemoveCartAsync(int cartId, CancellationToken cancellationToken);
    Task CleanUpAsync();
    Task<Result> AddItemAsync(string userId, CartItemRequest request, CancellationToken cancellationToken);
    Task<Result<CartResponse>> GetAsync(string userId, CancellationToken cancellationToken);
    Task<Result> UpdateQuantityAsync(string userId, int itemId, UpdateQuantityRequest request, CancellationToken cancellationToken);
    Task<Result> RemoveItemAsync(string userId, int itemId, CancellationToken cancellationToken);
}