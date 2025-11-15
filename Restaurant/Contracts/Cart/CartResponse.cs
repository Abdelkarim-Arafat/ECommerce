namespace ECommerce.Contracts.Cart;

public record CartResponse(
    int Id,
    decimal TotalPrice,
    IEnumerable<CartItemResponse> CartItems
);
