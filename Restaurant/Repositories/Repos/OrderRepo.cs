namespace ECommerce.Repositories.Repos;

public class OrderRepo(ApplicationDbContext context) : IOrderRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<IList<Order>> GetCancelledOrdersAsync()
        =>  await _context.Orders
        .Include(x => x.Items)
        .Where(x => x.OrderStatus == Enums.OrderStatus.Cancelled).ToListAsync();
    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveOrderAsync(Order order)
    {
        _context.OrderItems.RemoveRange(order.Items);
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(cancellationToken);
        await Task.CompletedTask;
    }

    public IQueryable<Order> QueryByUserId(string userId)
        => _context.Orders.AsNoTracking().Where(x => x.UserId == userId);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
