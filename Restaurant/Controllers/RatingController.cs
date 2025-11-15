using ECommerce.Contracts.Rating;
using ECommerce.Extensions;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Controllers;
[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("FixedLimiter")]
public class RatingsController(IRatingService ratingService) : ControllerBase
{
    private readonly IRatingService _ratingService = ratingService;

    [Authorize]
    [HttpPost("{productId:int}")]
    public async Task<IActionResult> AddRating(
        int productId,
        [FromBody] RatingRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _ratingService.AddRating(User.GetId(), productId, request, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [AllowAnonymous]
    [HttpGet("{productId:int}")]
    public async Task<IActionResult> GetProductRatingDetails(int productId, CancellationToken cancellationToken)
    {
        var result = await _ratingService.GetRatingDetailsAsync(productId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : NotFound(result);
    }
}
