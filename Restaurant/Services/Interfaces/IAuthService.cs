
namespace ECommerce.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponse>> LoginAsync(string Email, string Password, CancellationToken cancellationToken);
    Task<Result<AuthResponse>> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken);
    Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request);
    Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request);
    Task<Result> ResetPasswordAsync(ResetPasswordRequest request);
    Task<Result> SendResetPasswordEmailAsync(string Email);
    Task ClearUnConfirmedUsersAsync();
}
