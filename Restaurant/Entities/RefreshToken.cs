namespace ECommerce.Entities;
[Owned]
public class RefreshToken
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresOn { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? RevokedOn { get; set; }
    // when use this Field each time will check on the condition with the current values that use
    public bool IsExpired => DateTime.UtcNow >= ExpiresOn; // this Read-Only property
    public bool IsActive => RevokedOn is null && IsExpired is false;
}
