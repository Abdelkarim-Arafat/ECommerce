namespace ECommerce.Authentication;

public interface IJwtProvider
{
    (string Token, int ExpiresIn) GenerateToken(ApplicationUser user, IEnumerable<string> role, IEnumerable<string> permissions);
    public Result<string> ValidationToken(string token);
}
