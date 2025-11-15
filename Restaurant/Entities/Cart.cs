namespace ECommerce.Entities;

public class Cart
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    public ApplicationUser User { get; set; } = null!;
    public ICollection<CartItem> Items { get; set; } = [];
}
