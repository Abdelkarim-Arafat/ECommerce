namespace ECommerce.Entities;

public class Product : AudiTableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public int UnitsInStock { get; set; }
    public bool IsAvailable => UnitsInStock != 0;
    public string? ImageUrl { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<Rating> Ratings { get; set; } = [];
}
