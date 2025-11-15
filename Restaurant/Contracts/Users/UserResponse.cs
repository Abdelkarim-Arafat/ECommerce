namespace ECommerce.Contracts.Users;

public record UserResponse(
    string Id,
    string Name,
    string Email,
    string PhoneNumber,
    IEnumerable<UserAddress> UserAddresses,
    bool IsDisabled,
    IEnumerable<string> Roles
);