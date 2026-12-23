using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configures the EF Core mapping for the order item entity.
    /// </summary>
    internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        /// <summary>
        /// Configures the entity type mapping.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("order_items");

            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).HasColumnName("id");
            builder.Property(i => i.OrderRestaurantPartId).IsRequired().HasColumnName("order_restaurant_part_id");
            builder.Property(i => i.DishId).IsRequired().HasColumnName("dish_id");
            builder.Property(i => i.DishName).IsRequired().HasColumnName("dish_name");
            builder.Property(i => i.UnitPrice).IsRequired().HasColumnName("unit_price");
            builder.Property(i => i.Quantity).IsRequired().HasColumnName("quantity");
            builder.Property(i => i.CreatedAt).IsRequired().HasColumnName("created_at");
            builder.Property(i => i.UpdatedAt).IsRequired().HasColumnName("updated_at");

            builder.HasOne(i => i.OrderRestaurantPart)
                   .WithMany(p => p.Items)
                   .HasForeignKey(i => i.OrderRestaurantPartId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Dish>()
                   .WithMany()
                   .HasForeignKey(i => i.DishId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(i => i.OrderRestaurantPartId);
        }
    }
}
