namespace ECommerce.Contracts.Users;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
            .Matches(RegexPatterns.Password)
            .WithMessage("Password must contain at least one lowercase, one uppercase, one number, and one special character")
            .NotEqual(x => x.CurrentPassword)
            .WithMessage("New password cannot be the same as the current password");
    }
}