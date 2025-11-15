using ECommerce.Enums;

namespace ECommerce.Contracts.Order;

public record OrderRequest(
    ShippingAddressResponse ShippingAddress,
    PaymentMethod PaymentMethod
);
