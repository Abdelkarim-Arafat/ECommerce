using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace ECommerce.Persistence.EntityConfiguration;

public class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(x => x.Name).IsRequired().HasMaxLength(50);
        builder.Property(x => x.IsDisable).HasDefaultValue(false);

        builder.OwnsMany(x => x.RefreshTokens).ToTable("RefreshTokens")
            .WithOwner().HasForeignKey("UserId");

        builder.HasMany(x => x.UserAddresses)
            .WithOne()
            .HasForeignKey(x => x.UserId);

        builder.HasOne(x => x.Cart)
            .WithOne(x => x.User)
            .HasForeignKey<Cart>(x => x.UserId);

        builder.HasMany(x => x.Ratings)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);


        builder.HasMany(x => x.Orders)
            .WithOne(x => x.User)
            .HasForeignKey(x => x.UserId);

        builder.HasData(new ApplicationUser
        {
            Id = DefaultUsers.AdminId,
            Name = "Admin",
            UserName = DefaultUsers.AdminEmail,
            NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
            Email = DefaultUsers.AdminEmail,
            NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
            SecurityStamp = DefaultUsers.AdminSecurityStamp,
            ConcurrencyStamp = DefaultUsers.AdminConcurrencyStamp,
            EmailConfirmed = true,
            PasswordHash = DefaultUsers.AdminPassword,
            Cart = null!,
            CreatedAt = null
        });
    }
}
