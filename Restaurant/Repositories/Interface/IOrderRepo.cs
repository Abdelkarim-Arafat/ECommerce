namespace ECommerce.Repositories.Interface;

public interface IOrderRepo
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Order order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Order order, CancellationToken cancellationToken = default);
    IQueryable<Order> QueryByUserId(string userId);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IList<Order>> GetCancelledOrdersAsync();
    Task RemoveOrderAsync(Order order);
}
