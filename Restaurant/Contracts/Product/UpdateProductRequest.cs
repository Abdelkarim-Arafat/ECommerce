namespace ECommerce.Contracts.Product;

public record UpdateProductRequest(
    string Name,
    decimal Price,
    string Description,
    int UnitsInStock
);
