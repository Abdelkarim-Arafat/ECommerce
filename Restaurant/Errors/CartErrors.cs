namespace ECommerce.Errors;

public class CartErrors
{
    public static readonly Error itemNotFound =
        new("CartItem.NoteFound", "this cart item is not found", StatusCodes.Status404NotFound);

    public static readonly Error EmptyCart =
        new("Cart.Empty", "this cart  is empty", StatusCodes.Status400BadRequest);
}
