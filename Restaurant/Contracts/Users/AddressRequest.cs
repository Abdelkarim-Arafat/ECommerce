namespace ECommerce.Contracts.Users;

public record AddressRequest(
    string Street,
    string City,
    string Country
);
