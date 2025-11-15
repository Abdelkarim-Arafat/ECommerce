using System.Security.Claims;

namespace ECommerce.Extensions;

public static class UserExtension
{
    public static string GetId(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
