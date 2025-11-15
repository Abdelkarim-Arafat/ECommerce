using ECommerce.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Persistence.EntityConfiguration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.OwnsOne(x => x.Address, owned =>
        {
            owned.WithOwner();
            builder.Property(x => x.TotalAmount)
            .HasColumnType("DECIMAL(18,2)");

            owned.Property(x => x.RecipientName).HasMaxLength(50).HasColumnName("RecipientName");
            owned.Property(x => x.PhoneNumber).HasMaxLength(50).HasColumnName("PhoneNumber");
            owned.Property(x => x.Street).HasMaxLength(50).HasColumnName("Street");
            owned.Property(x => x.City).HasMaxLength(50).HasColumnName("City");
            owned.Property(x => x.Country).HasMaxLength(50).HasColumnName("Country");
        });


        builder.HasMany(x => x.Items)
            .WithOne(x => x.Order)
            .HasForeignKey(x => x.OrderId);

        builder.Property(x => x.PaymentStatus)
            .HasConversion(
                // This tells EF how to convert from enum → string
                to => to.ToString(),
                // This tells EF how to convert from string → enum
                from => Enum.Parse<PaymentStatus>(from)
            );

        builder.Property(x => x.PaymentMethod)
            .HasConversion(
                to => to.ToString(),
                from => Enum.Parse<PaymentMethod>(from)
            );

        builder.Property(x => x.OrderStatus)
            .HasConversion(
                to => to.ToString(),
                from => Enum.Parse<OrderStatus>(from)
            );
    }
}
