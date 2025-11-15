namespace ECommerce.Contracts.Order;

public record OrderItemResponse(
     int Id,
     string ProductName,
     int ProductId,
     decimal UnitPrice,
     int Quantity,
     decimal SubTotal,
     string? ImageUrl
);