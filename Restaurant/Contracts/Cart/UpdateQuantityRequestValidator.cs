namespace ECommerce.Contracts.Cart;

public class UpdateQuantityRequestValidator : AbstractValidator<UpdateQuantityRequest>
{
    public UpdateQuantityRequestValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}
