namespace ECommerce.Errors;

public class OrderErrors
{
    public static readonly Error OrderNotFound =
        new("Order.NoteFound", "this Order is not found", StatusCodes.Status404NotFound);

    public static readonly Error Processed = 
        new Error("Order.Processed", "This order has already been processed", StatusCodes.Status400BadRequest);

    public static readonly Error NotAllowedToCancel =
        new Error("Order.NotAllowedToCancel", "This order has already been processed Not allowed to cancel it", StatusCodes.Status400BadRequest);
}
