namespace ECommerce.Controllers;
[Route("[controller]/{userId}")]
[ApiController , Authorize]
public class CartController(ICartService cartService) : ControllerBase
{
    private readonly ICartService _cartService = cartService;

    [HttpGet("")]
    [HasPermission(Permissions.GetCart)]
    public async Task<IActionResult> GetCart(string userId, CancellationToken cancellationToken)
    {
        var result = await _cartService.GetAsync(userId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("")]
    [HasPermission(Permissions.AddCartItem)]
    public async Task<IActionResult> AddItem(string userId, [FromBody] CartItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _cartService.AddItemAsync(userId, request, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("update/{itemId:int}")]
    [HasPermission(Permissions.updateCart)]
    public async Task<IActionResult> UpdateItem(string userId, int itemId, [FromBody] UpdateQuantityRequest request, CancellationToken cancellationToken)
    {
        var result = await _cartService.UpdateQuantityAsync(userId, itemId, request, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("delete/{itemId:int}")]
    [HasPermission(Permissions.updateCart)]
    public async Task<IActionResult> RemoveItem(string userId, int itemId, CancellationToken cancellationToken)
    {
        var result = await _cartService.RemoveItemAsync(userId, itemId, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
