using ECommerce.Contracts.Rating;

namespace ECommerce.Services.Interfaces;

public interface IRatingService
{
    Task<Result> AddRating(string userId, int productId, RatingRequest request, CancellationToken cancellationToken);
    Task<Result<RatingResponse>> GetRatingDetailsAsync(int productId, CancellationToken cancellationToken);
}
