namespace ECommerce.Contracts.Users;

public record UpdateProfileRequest(
    string Name,
    string PhoneNumber
);