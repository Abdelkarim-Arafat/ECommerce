namespace ECommerce.Contracts.CheckOut;

public record CheckOutResponse(
    string Message,
    string RedirectUrl
);