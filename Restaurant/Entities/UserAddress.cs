namespace ECommerce.Entities;

public class UserAddress
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
