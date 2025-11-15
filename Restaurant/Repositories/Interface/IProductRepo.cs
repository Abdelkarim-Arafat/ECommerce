namespace ECommerce.Repositories.Interface;

public interface IProductRepo
{
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, int categoryId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameExceptIdAsync(string name, int productId, CancellationToken cancellationToken = default);
    Task AddAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
    IQueryable<Product> QueryAll(bool includeNotAvailable = false);
    IQueryable<Product> QueryByCategory(int categoryId, bool includeNotAvailable = false);
}
