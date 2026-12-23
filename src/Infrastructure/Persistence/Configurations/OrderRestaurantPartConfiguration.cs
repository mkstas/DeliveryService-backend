using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configures the EF Core mapping for the order restaurant part entity.
    /// </summary>
    internal class OrderRestaurantPartConfiguration : IEntityTypeConfiguration<OrderRestaurantPart>
    {
        /// <summary>
        /// Configures the entity type mapping.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<OrderRestaurantPart> builder)
        {
            builder.ToTable("order_restaurant_parts");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).HasColumnName("id");
            builder.Property(p => p.OrderId).IsRequired().HasColumnName("order_id");
            builder.Property(p => p.RestaurantId).IsRequired().HasColumnName("restaurant_id");
            builder.Property(p => p.RestaurantAddressId).HasColumnName("restaurant_address_id");
            builder.Property(p => p.Status).IsRequired().HasColumnName("status");
            builder.Property(p => p.CreatedAt).IsRequired().HasColumnName("created_at");
            builder.Property(p => p.UpdatedAt).IsRequired().HasColumnName("updated_at");

            builder.HasOne(p => p.Order)
                   .WithMany(o => o.RestaurantParts)
                   .HasForeignKey(p => p.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Restaurant)
                   .WithMany()
                   .HasForeignKey(p => p.RestaurantId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.RestaurantAddress)
                   .WithMany()
                   .HasForeignKey(p => p.RestaurantAddressId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Navigation(p => p.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
            builder.HasIndex(p => p.OrderId);
            builder.HasIndex(p => p.RestaurantId);
        }
    }
}
