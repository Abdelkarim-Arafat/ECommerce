namespace ECommerce.Repositories.Repos;

public class ProductRepo(ApplicationDbContext context) : IProductRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await _context.Products.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistByIdAsync(int productId , CancellationToken cancellationToken = default)
        => await _context.Products.AnyAsync(x => x.Id == productId, cancellationToken);

    public async Task<bool> ExistsByNameAsync(string name, int categoryId, CancellationToken cancellationToken = default)
        => await _context.Products.AnyAsync(x => x.Name.ToLower() == name.ToLower() && x.CategoryId == categoryId, cancellationToken);

    public async Task<bool> ExistsByNameExceptIdAsync(string name, int productId, CancellationToken cancellationToken = default)
        => await _context.Products.AnyAsync(x => x.Id != productId && x.Name.ToLower() == name.ToLower(), cancellationToken);

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _context.Products.AddAsync(product, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);
        await Task.CompletedTask;
    }


    public IQueryable<Product> QueryAll(bool includeNotAvailable = false)
        => _context.Products.AsNoTracking().Where(x => x.UnitsInStock > 0 || includeNotAvailable);

    public IQueryable<Product> QueryByCategory(int categoryId, bool includeNotAvailable = false)
        => _context.Products.AsNoTracking().Where(x => x.CategoryId == categoryId && (x.UnitsInStock > 0 || includeNotAvailable));
}
