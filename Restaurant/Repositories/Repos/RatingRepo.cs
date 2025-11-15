namespace ECommerce.Repositories.Repos;

public class RatingRepo(ApplicationDbContext context): IRatingRepo
{
    private readonly ApplicationDbContext _context = context;

    public async Task<Rating?> GetAsync(string userId , int productId , CancellationToken cancellationToken)
        => await _context.Ratings.FirstOrDefaultAsync(x => x.UserId ==  userId && x.ProductId == productId , cancellationToken);

    public async Task<int> GetNumberOfStarAsync(int productId, int numberOfStar, CancellationToken cancellationToken)
        => await _context.Ratings
        .Where(x => x.ProductId == productId && x.Stars == numberOfStar).CountAsync(cancellationToken);

    public async Task<IEnumerable<Rating>> GetProductRatingsByIdAsync(int productId , CancellationToken cancellationToken)
        => await _context.Ratings.Where(x => x.ProductId == productId).ToListAsync(cancellationToken);

    public async Task AddAsync(Rating rating , CancellationToken cancellationToken)
    {
        await _context.Ratings.AddAsync(rating , cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(Rating rating, CancellationToken cancellationToken)
    {
        _context.Ratings.Update(rating);
        await _context.SaveChangesAsync(cancellationToken);
        await Task.CompletedTask;
    }
}
