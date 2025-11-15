using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace ECommerce.Repositories.Repos;

public class UserRepo(ApplicationDbContext context , UserManager<ApplicationUser> userManager) : IUserRepo
{
    private readonly ApplicationDbContext _context = context;
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    public IQueryable<UserResponse> GetAll()
         => _userManager.Users
        .Join(_context.UserRoles,
            u => u.Id,
            ur => ur.UserId,
            (u, ur) => new
            {
                u,
                ur
            })
        .Join(_context.Roles,
            combined => combined.ur.RoleId,
            r => r.Id,
            (combined, r) => new
            {
                combined.u.Id,
                combined.u.Name,
                combined.u.PhoneNumber,
                combined.u.IsDisable,
                combined.u.UserAddresses,
                combined.u.Email,
                RoleName = r.Name
            })
        .GroupBy(g => new { g.Id, g.Name, g.Email, g.UserAddresses, g.PhoneNumber, g.IsDisable })
        .Where(g => !g.Any(x => x.RoleName == DefaultRoles.Member))
        .Select(x => new UserResponse
        (
            x.Key.Id,
            x.Key.Name,
            x.Key.Email!,
            x.Key.PhoneNumber!,
            x.Key.UserAddresses,
            x.Key.IsDisable,
            x.Select(r => r.RoleName)!
        ));

public async Task<UserAddress?> GetAddressByIdAsync(string userId, int addressId, CancellationToken cancellationToken = default)
        => await _context.UserAddresses.FirstOrDefaultAsync(x => x.Id == addressId && x.UserId == userId, cancellationToken);

    public async Task<UserAddress> AddAddressAsync(string userId, UserAddress address, CancellationToken cancellationToken = default)
    {
        address.UserId = userId;
        await _context.UserAddresses.AddAsync(address, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return address;
    }

    public async Task DeleteAddressAsync(UserAddress address, CancellationToken cancellationToken = default)
    {
        _context.UserAddresses.Remove(address);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
