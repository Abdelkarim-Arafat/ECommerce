namespace ECommerce.Repositories.Interface;

public interface ICartRepo
{
    Task<Cart> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    Task<Cart> CreateCartAsync(string userId , CancellationToken cancellationToken);
    Task<CartItem?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default);
    Task<CartItem?> GetItemAsync(int cartId, int productId, CancellationToken cancellationToken = default);
    Task AddItemAsync(CartItem item, CancellationToken cancellationToken = default);
    Task UpdateItemAsync(CartItem item, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(CartItem item, CancellationToken cancellationToken = default);
    Task<IList<Cart>> GetAll(CancellationToken cancellationToken = default);
    Task RemoveCartAsync(int cartId, CancellationToken cancellationToken = default);
}
