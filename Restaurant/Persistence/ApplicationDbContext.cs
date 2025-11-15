using ECommerce.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ECommerce.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
    IHttpContextAccessor httpContextAccessor
    ) : IdentityDbContext(options)
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Rating> Ratings { get; set; }

    public DbSet<UserAddress> UserAddresses { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        var cascadedFKs = builder.Model.GetEntityTypes()
            .SelectMany(x => x.GetForeignKeys()).Where(x => x.DeleteBehavior == DeleteBehavior.Cascade && !x.IsOwnership);

        foreach (var cascadedFK in cascadedFKs) cascadedFK.DeleteBehavior = DeleteBehavior.Restrict;
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(builder);
    }
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker.Entries<AudiTableEntity>();

        foreach (var entry in entries)
        {
            var CurrentUserId = _httpContextAccessor.HttpContext!.User.GetId();
            if (entry.State == EntityState.Added)
            {
                entry.Property(x => x.CreatedById).CurrentValue = CurrentUserId!;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(x => x.UpdatedById).CurrentValue = CurrentUserId!;
                entry.Property(x => x.UpdatedOn).CurrentValue = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
