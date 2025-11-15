namespace ECommerce.Entities;

public class Rating
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int ProductId { get; set; }
    public int Stars { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
