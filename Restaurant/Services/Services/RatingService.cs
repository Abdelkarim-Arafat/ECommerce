using ECommerce.Contracts.Rating;

namespace ECommerce.Services.Services;

public class RatingService(IRatingRepo ratingRepo , UserManager<ApplicationUser> userManager, IProductRepo productRepo) : IRatingService
{
    private readonly IRatingRepo _ratingRepo = ratingRepo;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IProductRepo _productRepo = productRepo;

    public async Task<Result> AddRating(string userId , int productId , RatingRequest request , CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return Result.Failure(UserErrors.NotFound);

        var product = await _productRepo.GetByIdAsync(productId , cancellationToken);
        if(product == null) return Result.Failure(ProductErrors.NotFound);

        var isExist = await _ratingRepo.GetAsync(userId , productId , cancellationToken);
        if (isExist is null)
        {
            var newRating = request.Adapt<Rating>();
            newRating.UserId = userId;
            newRating.ProductId = productId;
            await _ratingRepo.AddAsync(newRating, cancellationToken);
        }
        else
        {
            request.Adapt(isExist);
            await _ratingRepo.UpdateAsync(isExist, cancellationToken);
        }
        
        return Result.Success();
    }

    public async Task<Result<RatingResponse>> GetRatingDetailsAsync(int productId , CancellationToken cancellationToken = default)
    {
        var ratings = await _ratingRepo.GetProductRatingsByIdAsync(productId, cancellationToken);

        double avg = ratings.Count() > 0 ? Math.Round(ratings.Average(x => x.Stars), 2) : 0.0;

        int[] stars = new int[5];
        for(int i = 1; i <= 5; i++)
        {
            stars[i - 1] = await _ratingRepo.GetNumberOfStarAsync(productId, i, cancellationToken);
        }

        return Result.Success(new RatingResponse(ratings.Count() , stars , avg));
    }
}
