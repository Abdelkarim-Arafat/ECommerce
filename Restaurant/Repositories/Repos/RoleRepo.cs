using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace ECommerce.Repositories.Repos;

public class RoleRepo(RoleManager<ApplicationRole> roleManager ,
    ApplicationDbContext context ,
    UserManager<ApplicationUser> userManager) : IRoleRepo
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly ApplicationDbContext _context = context;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public async Task<IList<string?>> GetPermissionsAsync(IList<string> roles , CancellationToken cancellationToken)
        =>  await _roleManager.Roles
            .Join(_context.RoleClaims,
                  role => role.Id,
                  claim => claim.RoleId,
                  (role, claim) => new { role, claim }
            )
            .Where(x => roles.Contains(x.role.Name!))
            .Select(x => x.claim.ClaimValue)
            .Distinct()
            .ToListAsync(cancellationToken);

    public async Task RemoveUserRolesAsync(string userId , CancellationToken cancellationToken)
        => await _context.UserRoles
                .Where(x => x.UserId == userId)
                .ExecuteDeleteAsync(cancellationToken);

    public async Task<ApplicationRole?> GetByIdAsync(string id)
        => await _roleManager.FindByIdAsync(id);

    public async Task<ApplicationRole?> GetByNameAsync(string name)
        => await _roleManager.FindByNameAsync(name);

    public async Task<IdentityResult> CreateAsync(ApplicationRole role)
        => await _roleManager.CreateAsync(role);

    public async Task<IdentityResult> UpdateAsync(ApplicationRole role)
        => await _roleManager.UpdateAsync(role);

    public async Task<IList<Claim>> GetClaimsAsync(ApplicationRole role)
        => await _roleManager.GetClaimsAsync(role);

    public async Task AddClaimsAsync(ApplicationRole role, IEnumerable<Claim> claims)
    {
        foreach (var claim in claims)
            await _roleManager.AddClaimAsync(role, claim);
    }

    public async Task RemoveClaimsAsync(ApplicationRole role, IEnumerable<Claim> claims)
    {
        foreach (var claim in claims)
            await _roleManager.RemoveClaimAsync(role, claim);
    }
}
