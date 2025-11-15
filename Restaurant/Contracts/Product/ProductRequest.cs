namespace ECommerce.Contracts.Product;

public record ProductRequest(
    string Name,
    string Description,
    int CategoryId,
    decimal Price,
    int UnitsInStock
);