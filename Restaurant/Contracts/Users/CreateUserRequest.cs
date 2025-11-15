namespace ECommerce.Contracts.Users;

public record CreateUserRequest(
    string Name,
    string Email,
    string Password,
    IList<string> Roles
);