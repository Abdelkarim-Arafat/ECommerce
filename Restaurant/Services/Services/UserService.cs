using Microsoft.Extensions.Caching.Hybrid;
using System.Threading;

namespace ECommerce.Services.Services;

public class UserService(
    UserManager<ApplicationUser> userManager,
    IUserRepo userRepo,
    RoleManager<ApplicationRole> roleManager,
    IRoleService roleService,
    IWebHostEnvironment webHostEnvironment,
    HybridCache hybridCache,
    IRoleRepo roleRepo
    ) : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly IUserRepo _userRepo = userRepo;
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly IRoleService _roleService = roleService;
    private readonly HybridCache _hybridCache = hybridCache;
    private readonly IRoleRepo _roleRepo = roleRepo;
    private readonly string imagePath = $"{webHostEnvironment.WebRootPath}/Images/Users";
    private readonly string _prefixCache = "user";

    public async Task<Result<UserResponse>> AddAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var emailIsExist = await _userManager.Users.AnyAsync(x => x.Email == request.Email, cancellationToken);
        if (emailIsExist)
            return Result.Failure<UserResponse>(UserErrors.DuplicatedEmail);

        var allowedRoles = await _roleService.GetAllAsync(false, cancellationToken);

        var invalidRoles = request.Roles.Except(allowedRoles.Select(x => x.Name));

        if (invalidRoles.Any())
            return Result.Failure<UserResponse>(UserErrors.InvalidRoles);

        var user = request.Adapt<ApplicationUser>();

        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            await _userManager.AddToRolesAsync(user, request.Roles);

            var response = (user, request.Roles).Adapt<UserResponse>();

            await _hybridCache.RemoveAsync(_prefixCache);

            return Result.Success(response);
        }
        var error = result.Errors.First();

        return Result.Failure<UserResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();
        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<PaginatedList<UserResponse>> GetAllAsync(FiltersRequest request , CancellationToken cancellationToken)
    {
        var query = _userRepo.GetAll();

        return await PaginatedList<UserResponse>
                    .CreateAsync(query, request.PageNumber, request.PageSize, cancellationToken);
    }

    public async Task<Result<string>> UploadImageAsync(string userId, IFormFile img, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure<string>(UserErrors.NotFound);

        if (!string.IsNullOrEmpty(user.AvatarUrl))
        {
            var oldPath = Path.Combine(webHostEnvironment.WebRootPath, user.AvatarUrl);
            if (File.Exists(oldPath)) File.Delete(oldPath);
        }

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
        string path = Path.Combine(imagePath, fileName);
        using FileStream stream = File.Create(path);
        await img.CopyToAsync(stream, cancellationToken);

        user.AvatarUrl = $"Images/Users/{fileName}";
        await _userManager.UpdateAsync(user);

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey, cancellationToken);

        return Result.Success(user.AvatarUrl);
    }

    public async Task<Result> DeleteImageAsync(string userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure(UserErrors.NotFound);

        if (!string.IsNullOrEmpty(user.AvatarUrl))
        {
            var path = Path.Combine(webHostEnvironment.WebRootPath, user.AvatarUrl);
            if (File.Exists(path)) File.Delete(path);

            user.AvatarUrl = null;
            await _userManager.UpdateAsync(user);
        }

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey, cancellationToken);
        return Result.Success();
    }
    public async Task<Result<UserResponse>> GetByIdAsync(string id)
    {
        var user = await _userManager.Users
            .Include(x => x.UserAddresses).FirstOrDefaultAsync(x => x.Id == id);
        if (user is null)
            return Result.Failure<UserResponse>(UserErrors.NotFound);

        var roles = await _userManager.GetRolesAsync(user);

        return Result.Success((user, roles).Adapt<UserResponse>());
    }

    public async Task<Result<UserProfileResponse>> GetUserProfileAsync(string userId)
    {
        var user = await _userManager.Users
            .Where(x => x.Id == userId)
            .ProjectToType<UserProfileResponse>()
            .SingleAsync();

        string cacheKey = $"{_prefixCache}:{userId}";
        var result = await _hybridCache.GetOrCreateAsync(
            cacheKey,
            entry => new ValueTask<UserProfileResponse>(user.Adapt<UserProfileResponse>())
        );

        return Result.Success(result);
    }

    public async Task<Result> ToggleStatus(string userId)
    {
        if (await _userManager.FindByIdAsync(userId) is not { } user)
            return Result.Failure(UserErrors.NotFound);

        user.IsDisable = !user.IsDisable;

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> Unlock(string id)
    {
        if (await _userManager.FindByIdAsync(id) is not { } user)
            return Result.Failure(UserErrors.NotFound);

        var result = await _userManager.SetLockoutEndDateAsync(user, null);

        if (result.Succeeded)
            return Result.Success();

        var error = result.Errors.First();

        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> UpdateAsync(string userId, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure(UserErrors.NotFound);

        if (await _userManager.Users.AnyAsync(x => x.Id != user.Id && x.Email == user.Email, cancellationToken))
            return Result.Failure(UserErrors.DuplicatedEmail);

        var allowedRoles = await _roleService.GetAllAsync(false, cancellationToken);

        if (request.Roles.Except(allowedRoles.Select(x => x.Name)).Any())
            return Result.Failure(UserErrors.InvalidRoles);

        user = request.Adapt(user);

        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            await _roleRepo.RemoveUserRolesAsync(userId , cancellationToken);

            await _userManager.AddToRolesAsync(user, request.Roles);

            string cacheKey = $"{_prefixCache}:{userId}";
            await _hybridCache.RemoveAsync(cacheKey, cancellationToken);

            return Result.Success();
        }

        var error = result.Errors.First();
        return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request , CancellationToken cancellationToken = default)
    {
        await _userManager.Users
            .Where(x => x.Id == userId)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(x => x.Name, request.Name)
                .SetProperty(x => x.PhoneNumber, request.PhoneNumber)
            );

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey, cancellationToken);
        return Result.Success();
    }

    public async Task<Result<UserAddress>> AddAddressAsync(string userId, AddressRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return Result.Failure<UserAddress>(UserErrors.NotFound);

        var result = await _userRepo.AddAddressAsync(userId, request.Adapt<UserAddress>(), cancellationToken);

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey);
        return Result.Success(result);
    }

    public async Task<Result> DeleteAddressAsync(string userId, int addressId, CancellationToken cancellationToken = default)
    {
        var address = await _userRepo.GetAddressByIdAsync(userId, addressId, cancellationToken);

        if (address is null) return Result.Failure(UserErrors.AddressNotFound);

        await _userRepo.DeleteAddressAsync(address, cancellationToken);

        string cacheKey = $"{_prefixCache}:{userId}";
        await _hybridCache.RemoveAsync(cacheKey);
        return Result.Success();
    }
}
