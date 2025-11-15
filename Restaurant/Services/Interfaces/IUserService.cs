namespace ECommerce.Services.Interfaces;

public interface IUserService
{

    Task<Result<UserProfileResponse>> GetUserProfileAsync(string userId);
    Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request , CancellationToken cancellationToken);
    Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request);
    Task<PaginatedList<UserResponse>> GetAllAsync(FiltersRequest request, CancellationToken cancellationToken);
    Task<Result<UserResponse>> GetByIdAsync(string id);
    Task<Result<string>> UploadImageAsync(string userId, IFormFile img, CancellationToken cancellationToken);
    Task<Result<UserAddress>> AddAddressAsync(string userId, AddressRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAddressAsync(string userId, int addressId, CancellationToken cancellationToken);
    Task<Result<UserResponse>> AddAsync(CreateUserRequest request, CancellationToken cancellationToken);
    Task<Result> UpdateAsync(string id, UpdateUserRequest request, CancellationToken cancellationToken);
    Task<Result> ToggleStatus(string id);
    Task<Result> DeleteImageAsync(string userId, CancellationToken cancellationToken);
    Task<Result> Unlock(string id);
}
