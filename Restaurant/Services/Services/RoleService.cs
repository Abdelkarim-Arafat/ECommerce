using ECommerce.Contracts.Roles;
using System.Security.Claims;

namespace ECommerce.Services.Services;

public class RoleService(RoleManager<ApplicationRole> roleManager) : IRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;

    public async Task<Result<RoleDetailResponse>> AddAsync(RoleRequest request)
    {
        if (await _roleManager.FindByNameAsync(request.Name) is not null)
            return Result.Failure<RoleDetailResponse>(RoleErrors.DuplicatedRole);

        var allowedPermissions = Permissions.GetAllPermissions();

        if (request.Permissions.Except(allowedPermissions).Any())
            return Result.Failure<RoleDetailResponse>(RoleErrors.InvalidPermissions);

        var role = new ApplicationRole
        {
            Name = request.Name,
            ConcurrencyStamp = Guid.NewGuid().ToString()
        };

        var result = await _roleManager.CreateAsync(role);

        if (result.Succeeded)
        {
            foreach (var permission in request.Permissions)
            {
                await _roleManager.AddClaimAsync(role, new Claim(Permissions.Type, permission));
            }

            var response = new RoleDetailResponse(role.Id, role.Name, role.IsDeleted, request.Permissions);
            return Result.Success(response);
        }
        var error = result.Errors.First();
        return Result.Failure<RoleDetailResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }

    public async Task<IEnumerable<RoleResponse>> GetAllAsync(bool? includeDisabled, CancellationToken cancellationToken = default) =>
        await _roleManager.Roles
            .Where(x => !x.IsDefault && (!x.IsDeleted || includeDisabled.HasValue && includeDisabled.Value))
            .ProjectToType<RoleResponse>()
            .ToListAsync(cancellationToken);

    public async Task<Result<RoleDetailResponse>> GetAsync(string id)
    {
        if (await _roleManager.FindByIdAsync(id) is not { } role)
            return Result.Failure<RoleDetailResponse>(RoleErrors.RoleNotFound);

        var permissions = await _roleManager.GetClaimsAsync(role);

        var response = new RoleDetailResponse(role.Id, role.Name!, role.IsDeleted, permissions.Select(x => x.Value));

        return Result.Success(response);
    }

    public async Task<Result> ToggleStatusAsync(string id)
    {
        if (await _roleManager.FindByIdAsync(id) is not { } role)
            return Result.Failure<RoleDetailResponse>(RoleErrors.RoleNotFound);

        role.IsDeleted = !role.IsDeleted;

        await _roleManager.UpdateAsync(role);

        return Result.Success();
    }

    public async Task<Result> UpdateAsync(string id, RoleRequest request)
    {
        var roleIsExist = await _roleManager.Roles.AnyAsync(x => x.Name == request.Name && x.Id != id);
        if (roleIsExist)
            return Result.Failure<RoleDetailResponse>(RoleErrors.DuplicatedRole);

        if (await _roleManager.FindByIdAsync(id) is not { } role)
            return Result.Failure<RoleDetailResponse>(RoleErrors.RoleNotFound);

        var allowedPermissions = Permissions.GetAllPermissions();

        if (request.Permissions.Except(allowedPermissions).Any())
            return Result.Failure<RoleDetailResponse>(RoleErrors.InvalidPermissions);

        role.Name = request.Name;

        var result = await _roleManager.UpdateAsync(role);

        if (result.Succeeded)
        {
            var currentClaim = await _roleManager.GetClaimsAsync(role);

            var currentPermissions = currentClaim
                .Where(x => x.Type == Permissions.Type)
                .Select(x => x.Value)
                .ToList();

            var newPermissions = request.Permissions.Except(currentPermissions).ToList();
            var removedPermissions = currentPermissions.Except(request.Permissions).ToList();

            foreach (var permission in newPermissions)
            {
                var addResult = await _roleManager.AddClaimAsync(role, new Claim(Permissions.Type, permission));
                if (!addResult.Succeeded)
                {
                    var err = addResult.Errors.First();
                    return Result.Failure(new Error(err.Code, err.Description, StatusCodes.Status400BadRequest));
                }
            }

            foreach (var permission in removedPermissions)
            {
                var removeResult = await _roleManager.RemoveClaimAsync(role, new Claim(Permissions.Type, permission));
                if (!removeResult.Succeeded)
                {
                    var err = removeResult.Errors.First();
                    return Result.Failure(new Error(err.Code, err.Description, StatusCodes.Status400BadRequest));
                }
            }

            return Result.Success();
        }
        var error = result.Errors.First();

        return Result.Failure<RoleDetailResponse>(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
    }
}
