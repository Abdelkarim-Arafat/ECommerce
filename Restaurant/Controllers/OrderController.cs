using ECommerce.Contracts.Order;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Controllers;
[Route("[controller]")]
[ApiController]
[EnableRateLimiting("FixedLimiter")]
public class OrderController(IOrderService orderService) : ControllerBase
{
    private readonly IOrderService _orderService = orderService;

    [HttpPost("{userId}")]
    [HasPermission(Permissions.AddOrder)]
    public async Task<IActionResult> CreateOrder(string userId, [FromBody] OrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _orderService.CreateOrderAsync(userId, request, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }

    [HttpGet("{orderId:int}")]
    [HasPermission(Permissions.GetOrder)]
    public async Task<IActionResult> GetOrder(int orderId, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrderAsync(orderId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("{orderId:int}/cancel")]
    [HasPermission(Permissions.updateOrder)]
    public async Task<IActionResult> CancelOrder(int orderId, CancellationToken cancellationToken)
    {
        var result = await _orderService.CancelledAsync(orderId, cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblem();
    }
}

