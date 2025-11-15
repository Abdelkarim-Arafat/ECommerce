namespace ECommerce.Entities;

public class Category : AudiTableEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? ImageUrl { get; set; }
    public string? Description { get; set; } = string.Empty;
    public ICollection<Product> Products { get; set; } = [];
}
