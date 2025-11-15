namespace ECommerce.Repositories.Interface;

public interface IRatingRepo
{
    Task<Rating?> GetAsync(string userId, int productId, CancellationToken cancellationToken);
    Task AddAsync(Rating rating, CancellationToken cancellationToken);
    Task<IEnumerable<Rating>> GetProductRatingsByIdAsync(int productId, CancellationToken cancellationToken);
    Task UpdateAsync(Rating rating, CancellationToken cancellationToken);
    Task<int> GetNumberOfStarAsync(int productId, int numberOfStar, CancellationToken cancellationToken);
}
