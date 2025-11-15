namespace ECommerce.Repositories.Interface;

public interface ICategoryRepo
{
    Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
    Task AddAsync(Category category, CancellationToken cancellationToken = default);
    Task UpdateAsync(Category category, CancellationToken cancellationToken = default);
    IQueryable<Category> QueryAll(bool includeNotActive);
}
