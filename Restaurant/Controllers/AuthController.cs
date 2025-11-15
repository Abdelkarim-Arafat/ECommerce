using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Controllers;

[Route("Auth")]
[ApiController , EnableRateLimiting("FixedLimiter")]
public class AuthController(IAuthService authServices, ILogger<AuthController> logger) : ControllerBase
{
    private readonly IAuthService _authServices = authServices;
    private readonly ILogger<AuthController> _logger = logger;

    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request)
    {
        var result = await _authServices.ConfirmEmailAsync(request);
        return result.IsFailure ? result.ToProblem() : Ok();
    }

    [HttpPost("resend-confirm-email")]
    [EnableRateLimiting("EmailLimiter")]
    public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendConfirmationEmailRequest request)
    {
        var result = await _authServices.ResendConfirmationEmailAsync(request);
        return result.IsFailure ? result.ToProblem() : Ok();
    }

    [HttpPost("register")]
    [EnableRateLimiting("SignupLimiter")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await _authServices.RegisterAsync(request, cancellationToken);
        return result.IsFailure ? result.ToProblem() : Ok();
    }

    [HttpPost("")]
    [EnableRateLimiting("AuthStrict")]
    public async Task<IActionResult> Login([FromBody] LoginRequest Request, CancellationToken cancellationToken)
    {
        var authResult = await _authServices.LoginAsync(Request.Email, Request.Password, cancellationToken);

        _logger.LogInformation("Login Request for {Email}", Request.Email);

        return authResult.IsFailure? authResult.ToProblem() : Ok(authResult.Value);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest Request, CancellationToken cancellationToken)
    {
        var authResult = await _authServices.GetRefreshTokenAsync(Request.token, Request.refreshToken, cancellationToken);
        return authResult.IsFailure ? authResult.ToProblem() : Ok(authResult.Value);
    }

    [HttpPost("forgot-password")]
    [EnableRateLimiting("EmailLimiter")]
    public async Task<IActionResult> SendResetPasswordEmail([FromBody] string email)
    {
        var result = await _authServices.SendResetPasswordEmailAsync(email);
        return result.IsFailure ? result.ToProblem() : Ok();
    }

    [HttpPost("reset-password")]
    [EnableRateLimiting("AuthStrict")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _authServices.ResetPasswordAsync(request);
        return result.IsFailure ? result.ToProblem() : Ok();
    }
}
