namespace ECommerce.Contracts.Cart;

public record CartItemResponse(
    int Id,
    int Quantity,
    decimal SubTotal,
    ProductResponse Product
);
