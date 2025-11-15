namespace ECommerce.Repositories.Interface;

public interface IUserRepo
{
    IQueryable<UserResponse> GetAll();
    Task<UserAddress?> GetAddressByIdAsync(string userId, int addressId, CancellationToken cancellationToken = default);
    Task<UserAddress> AddAddressAsync(string userId, UserAddress address, CancellationToken cancellationToken = default);
    Task DeleteAddressAsync(UserAddress address, CancellationToken cancellationToken = default);
}
