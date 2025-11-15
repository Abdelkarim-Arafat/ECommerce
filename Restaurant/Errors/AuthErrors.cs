namespace ECommerce.Errors;

public class AuthErrors
{
    public static readonly Error NotValidToken =
        new("Token Error", "Not Valid Token", StatusCodes.Status400BadRequest);
}