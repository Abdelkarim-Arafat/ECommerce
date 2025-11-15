namespace ECommerce.Contracts.Users;

public record UserProfileResponse(
    string Email,
    string Name,
    string? PhoneNumber,
    IEnumerable<AddressRequest> UserAddresses,
    string? AvatarUrl
);