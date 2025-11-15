namespace ECommerce.Contracts.Order;

public class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    public OrderRequestValidator()
    {
        RuleFor(x => x.ShippingAddress.Street)
            .NotEmpty().WithMessage("Street is required")
            .MaximumLength(50).WithMessage("Street cannot exceed 100 characters");

        RuleFor(x => x.ShippingAddress.RecipientName)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(50).WithMessage("Name cannot exceed 100 characters");

        RuleFor(x => x.ShippingAddress.City)
            .NotEmpty().WithMessage("City is required")
            .MaximumLength(50).WithMessage("City cannot exceed 50 characters");

        RuleFor(x => x.ShippingAddress.PhoneNumber)
            .NotEmpty().WithMessage("Phone Number is required")
            .Matches(@"^\+?[0-9]{10,15}$")
            .WithMessage("Phone number must be between 10 and 15 digits and may start with '+'.");

        RuleFor(x => x.ShippingAddress.Country)
            .NotEmpty().WithMessage("Country is required")
            .MaximumLength(50).WithMessage("Country cannot exceed 50 characters");

        RuleFor(x => x.PaymentMethod).IsInEnum();
    }
}
