namespace ECommerce.Contracts.Authentication;

public record AuthResponse(
    string Id,
    string Name,
    string Email,
    string Token,
    int ExpireIn,
    string RefreshToken,
    DateTime RefreshTokenExpiration
);
