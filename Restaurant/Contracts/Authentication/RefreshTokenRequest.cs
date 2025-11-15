namespace ECommerce.Contracts.Authentication;

public record RefreshTokenRequest(
    string token,
    string refreshToken
);
