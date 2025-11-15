using ECommerce.Enums;

namespace ECommerce.Contracts.Order;

public record OrderResponse(
    int Id,
    decimal TotalAmount,
    bool IsCancelled,
    string? CheckOutSessionId,
    OrderStatus OrderStatus,
    PaymentMethod PaymentMethod,
    PaymentStatus PaymentStatus,
    ShippingAddressResponse Address,
    IEnumerable<OrderItemResponse> Items
);
