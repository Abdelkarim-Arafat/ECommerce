namespace ECommerce.Repositories.Repos;

public class CartRepo(ApplicationDbContext context) : ICartRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Cart> CreateCartAsync(string userId , CancellationToken cancellationToken)
    {
        var cart = new Cart { UserId = userId};
        await _context.Carts.AddAsync(cart , cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }
    public async Task<Cart> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null)
            cart = await CreateCartAsync(userId, cancellationToken);

        return cart;
    }

    public async Task<IList<Cart>> GetAll(CancellationToken cancellationToken = default)
        => await _context.Carts.Include(c => c.Items).ToListAsync(cancellationToken);

    public async Task<CartItem?> GetItemByIdAsync(int itemId, CancellationToken cancellationToken = default)
        => await _context.CartItems.Include(x => x.Product).FirstOrDefaultAsync(x => x.Id == itemId, cancellationToken);

    public async Task<CartItem?> GetItemAsync(int cartId, int productId, CancellationToken cancellationToken = default)
        => await _context.CartItems
        .FirstOrDefaultAsync(x => x.CartId == cartId && x.ProductId == productId, cancellationToken);

    public async Task AddItemAsync(CartItem item, CancellationToken cancellationToken = default)
    {
        await _context.CartItems.AddAsync(item, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task UpdateItemAsync(CartItem item, CancellationToken cancellationToken = default)
    {
        _context.CartItems.Update(item);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveItemAsync(CartItem item, CancellationToken cancellationToken = default)
    {
        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveCartAsync(int cartId, CancellationToken cancellationToken = default)
    {
        var items = await _context.CartItems
            .Where(x => x.CartId == cartId)
            .ToListAsync(cancellationToken);

        _context.CartItems.RemoveRange(items);

        var cart = await _context.Carts
            .Where(x => x.Id == cartId)
            .SingleOrDefaultAsync(cancellationToken);

        _context.Carts.Remove(cart!);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
