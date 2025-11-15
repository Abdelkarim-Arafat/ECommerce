using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
namespace ECommerce.Authentication;

public class JwtProvider(IOptions<JwtOptions> JwtOptions) : IJwtProvider
{
    private readonly JwtOptions _jwtOptions = JwtOptions.Value;
    public (string Token, int ExpiresIn) GenerateToken(ApplicationUser user, IEnumerable<string> roles, IEnumerable<string> permissions)
    {
        Claim[] claims = [
            new Claim(JwtRegisteredClaimNames.Sub , user.Id),
            new Claim(JwtRegisteredClaimNames.Email , user.Email!),
            new Claim(JwtRegisteredClaimNames.Name , user.Name),
            new Claim(JwtRegisteredClaimNames.Jti , Guid.CreateVersion7().ToString()),
            new Claim(nameof(roles) , JsonSerializer.Serialize(roles) , JsonClaimValueTypes.JsonArray),
            new Claim(nameof(permissions) , JsonSerializer.Serialize(permissions) , JsonClaimValueTypes.JsonArray),
        ];

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            signingCredentials: signingCredentials
        );

        return (Token: new JwtSecurityTokenHandler().WriteToken(token), ExpiresIn: _jwtOptions.ExpiryMinutes * 60);
    }

    public Result<string> ValidationToken(string token)
    {
        var TokenHandler = new JwtSecurityTokenHandler();
        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));
        try
        {
            TokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = symmetricSecurityKey,
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validationToken);

            var jwtToken = (JwtSecurityToken)validationToken;
            var value = jwtToken.Claims.FirstOrDefault(x => x.Type == JwtRegisteredClaimNames.Sub)!.Value;

            return Result.Success(value);
        }
        catch (Exception)
        {
            return Result.Failure<string>(AuthErrors.NotValidToken);
        }
    }
}
