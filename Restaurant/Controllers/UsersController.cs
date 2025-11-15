namespace ECommerce.Controllers;

[Route("[controller]")]
[ApiController]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost("")]
    [HasPermission(Permissions.AddUsers)]
    public async Task<IActionResult> Add([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.AddAsync(request, cancellationToken);

        return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { result.Value.Id }, result.Value) : result.ToProblem();
    }

    [HttpGet("")]
    [HasPermission(Permissions.GetUsers)]
    public async Task<IActionResult> GetAll(FiltersRequest request , CancellationToken cancellationToken)
    {
        return Ok(await _userService.GetAllAsync(request , cancellationToken));
    }

    [HttpGet("{id}")]
    [HasPermission(Permissions.GetUsers)]
    public async Task<IActionResult> GetById([FromRoute] string id)
    {
        var result = await _userService.GetByIdAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("{id}")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> Update([FromRoute] string id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateAsync(id, request, cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id}/update-profile")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> UpdateProfile([FromRoute] string id, [FromBody] UpdateProfileRequest request , CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateProfileAsync(id, request , cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id}/toggle-status")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> ToggleStatus([FromRoute] string id)
    {
        var result = await _userService.ToggleStatus(id);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("{id}/unlock")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> Unlock([FromRoute] string id)
    {
        var result = await _userService.Unlock(id);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("{id}/add-address")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> AddAddress(string id, AddressRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.AddAddressAsync(id, request, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("{id}/get-profile")]
    [HasPermission(Permissions.GetUsers)]
    public async Task<IActionResult> GetProfile(string id, CancellationToken cancellationToken)
    {
        var result = await _userService.GetUserProfileAsync(id);
        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{id}/upload-image")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> UploadImageProfile(string id, [FromForm] UploadImageRequest request, CancellationToken cancellationToken)
    {
        var result = await _userService.UploadImageAsync(id, request.Image, cancellationToken);
        return result.IsSuccess ? Ok(new { AvatarUrl = result.Value }) : result.ToProblem();
    }

    [HttpDelete("{id}/delete-image")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> DeleteImage(string id, CancellationToken cancellationToken)
    {
        var result = await _userService.DeleteImageAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id}/{addressId}")]
    [HasPermission(Permissions.UpdateUsers)]
    public async Task<IActionResult> DeleteAddress(string id, int addressId, CancellationToken cancellationToken)
    {
        var result = await _userService.DeleteAddressAsync(id, addressId, cancellationToken);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}