namespace ECommerce.Contracts.Order;

public record ShippingAddressResponse(
    string RecipientName,
    string PhoneNumber,
    string Street,
    string City,
    string Country
);
