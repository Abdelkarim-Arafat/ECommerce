namespace ECommerce.Errors;

public class CheckOutErrors
{
    public static readonly Error alreadyPaid =
        new("CheckOut.Paid", "this order  already paid", StatusCodes.Status400BadRequest);

    public static readonly Error Expired =
        new("CheckOut.Expire", "this order is expired", StatusCodes.Status400BadRequest);

    public static readonly Error NotFound =
        new("Session.NotFound", "Session is not found", StatusCodes.Status404NotFound);

}
