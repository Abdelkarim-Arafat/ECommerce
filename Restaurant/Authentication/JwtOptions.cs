using System.ComponentModel.DataAnnotations;

namespace ECommerce.Authentication;

public class JwtOptions
{
    public static string sectionName = "Jwt";

    [Required] public string Key { get; init; } = string.Empty;
    [Required] public string Issuer { get; init; } = string.Empty;
    [Required] public string Audience { get; init; } = string.Empty;
    [Required, Range(1, int.MaxValue, ErrorMessage = "invalid Expiry minute")]
    public int ExpiryMinutes { get; init; }
}
