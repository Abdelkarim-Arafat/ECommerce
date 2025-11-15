using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Persistence.EntityConfiguration;

public class RatingConfiguration : IEntityTypeConfiguration<Rating>
{
    public void Configure(EntityTypeBuilder<Rating> builder)
    {
        builder.ToTable("Ratings");
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.UserId);
        builder.HasIndex(r => r.ProductId);

        builder.Property(r => r.Comment)
            .HasMaxLength(500);

        builder
            .HasOne(r => r.Product)
            .WithMany(p => p.Ratings)
            .HasForeignKey(r => r.ProductId);
    }
}
