namespace ECommerce.Errors;

public class ProductErrors
{
    public static readonly Error NotFound =
        new("Product.Error", "Not Found", StatusCodes.Status400BadRequest);

    public static readonly Error DuplicatedProduct =
        new("Product.Duplicated", "another Product with the same Name is exist", StatusCodes.Status409Conflict);

    public static readonly Error itemNotFound =
        new("CartItem.NoteFound", "this cart item is not found", StatusCodes.Status404NotFound);

    public static readonly Error NotAvailable =
        new("Product.NotAvailable", "this product is not Available", StatusCodes.Status404NotFound);
}

