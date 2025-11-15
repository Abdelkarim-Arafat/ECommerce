namespace ECommerce.Errors;

public record UserErrors
{
    public static readonly Error credentialError =
        new("CredentialError", "Invalid UserName or Password", StatusCodes.Status400BadRequest);

    public static readonly Error LockedUser =
        new("User.LockedUser", "this User is Locked now", StatusCodes.Status401Unauthorized);

    public static readonly Error EmailNoteConfirmed =
        new("User.EmailNoteConfirmed", "Email is Note Confirmed", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidCode =
        new("User.InvalidCode", "Invalid Code", StatusCodes.Status401Unauthorized);

    public static readonly Error InvalidRoles =
        new("User.InvalidRoles", "Invalid Roles", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedConfirmation =
        new("User.DuplicatedConfirmation", "Email already Confirmed", StatusCodes.Status400BadRequest);

    public static readonly Error DisableUser =
        new("User.Disable", "this user is Disable", StatusCodes.Status401Unauthorized);

    public static readonly Error NotFound =
        new("User.NotFound", "User is not Found", StatusCodes.Status400BadRequest);

    public static readonly Error AddressNotFound =
        new("User.AddressNotFound", "Address is not Found", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedEmail =
        new("User.DuplicatedEmail", "this email already exist", StatusCodes.Status400BadRequest);

}
