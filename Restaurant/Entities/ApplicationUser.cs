namespace ECommerce.Entities;

public class ApplicationUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
    public bool IsDisable { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Rating> Ratings { get; set; } = [];
    public Cart Cart { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<UserAddress> UserAddresses { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
