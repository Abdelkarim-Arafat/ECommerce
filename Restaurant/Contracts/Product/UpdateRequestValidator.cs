namespace ECommerce.Contracts.Product;

public class UpdateRequestValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.UnitsInStock).GreaterThanOrEqualTo(0);
    }
}