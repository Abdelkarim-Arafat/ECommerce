namespace ECommerce.Contracts.Users;

public record UpdateUserRequest(
    string Email,
    IList<string> Roles,
    bool IsDisabled
);