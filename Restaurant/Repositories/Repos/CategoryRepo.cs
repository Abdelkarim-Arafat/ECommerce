namespace ECommerce.Repositories.Repos;

public class CategoryRepo(ApplicationDbContext context) : ICategoryRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
      => await _context.Categories
          .AsNoTracking()
          .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
        => await _context.Categories.AnyAsync(x => x.Name.ToLower() == name.ToLower(), cancellationToken);

    public async Task AddAsync(Category category, CancellationToken cancellationToken = default)
    {
        await _context.Categories.AddAsync(category, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(cancellationToken);
        await Task.CompletedTask;
    }
    public IQueryable<Category> QueryAll(bool includeNotActive)
        => _context.Categories
        .AsNoTracking()
        .Where(x => includeNotActive || x.IsActive);
}