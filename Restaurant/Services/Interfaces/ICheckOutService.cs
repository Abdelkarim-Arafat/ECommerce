namespace ECommerce.Services.Interfaces;

public interface ICheckOutService
{
    Task<Result> ExpireCheckOutSessionAsync(string sessionId);
    Task<Result<string>> CheckOutAsync(string userID, int orderId, CancellationToken cancellationToken);
    Task<Result<string>> RetrieveCheckOutSessionAsync(int orderId, CancellationToken cancellationToken);
}
