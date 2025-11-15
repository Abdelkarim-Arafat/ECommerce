using System.Security.Claims;

namespace ECommerce.Repositories.Interface;

public interface IRoleRepo
{
    Task<ApplicationRole?> GetByIdAsync(string id);
    Task<ApplicationRole?> GetByNameAsync(string name);
    Task RemoveUserRolesAsync(string userId, CancellationToken cancellationToken);
    Task<IList<string?>> GetPermissionsAsync(IList<string> roles, CancellationToken cancellationToken);
    Task<IdentityResult> CreateAsync(ApplicationRole role);
    Task<IdentityResult> UpdateAsync(ApplicationRole role);
    Task<IList<Claim>> GetClaimsAsync(ApplicationRole role);
    Task AddClaimsAsync(ApplicationRole role, IEnumerable<Claim> claims);
    Task RemoveClaimsAsync(ApplicationRole role, IEnumerable<Claim> claims);
}
