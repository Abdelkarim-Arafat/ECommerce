using ECommerce.Contracts.Rating;

namespace ECommerce.Contracts.Product;

public class ProductResponse
{
    public int Id { get; init; }
    public int CategoryId { get; init; }
    public string Name { get; init; }
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int UnitsInStock { get; init; }
    public string? ImageUrl { get; init; }
    public RatingResponse RatingResponse { get; set; }
}