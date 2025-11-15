namespace ECommerce.Contracts.Cart;

public class CartItemRequestValidator : AbstractValidator<CartItemRequest>
{
    public CartItemRequestValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
    }
}
