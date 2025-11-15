using ECommerce.Extensions;

namespace ECommerce.Controllers;
[Route("[controller]")]
[ApiController, Authorize]
public class CheckOutController(ICheckOutService checkOutService) : ControllerBase
{
    private readonly ICheckOutService _checkoutService = checkOutService;

    [HttpPost("{orderId:int}")]
    public async Task<IActionResult> CreateCheckoutSession(int orderId, CancellationToken cancellationToken)
    {
        var result = await _checkoutService.CheckOutAsync(User.GetId(), orderId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("retrieve/{orderId:int}")]
    public async Task<IActionResult> RetrieveSession(int orderId, CancellationToken cancellationToken)
    {
        var result = await _checkoutService.RetrieveCheckOutSessionAsync(orderId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("expire/{sessionId}")]
    public async Task<IActionResult> ExpireSession(string sessionId)
    {
        var result = await _checkoutService.ExpireCheckOutSessionAsync(sessionId);

        return result.IsSuccess ? Ok(result) : result.ToProblem();
    }
}
