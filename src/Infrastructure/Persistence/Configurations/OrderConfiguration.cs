using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    /// <summary>
    /// Configures the EF Core mapping for the order entity.
    /// </summary>
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        /// <summary>
        /// Configures the entity type mapping.
        /// </summary>
        /// <param name="builder">The builder.</param>
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("orders");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id).HasColumnName("id");
            builder.Property(o => o.UserId).IsRequired().HasColumnName("user_id");
            builder.Property(o => o.Status).IsRequired().HasColumnName("status");
            builder.Property(o => o.Address).IsRequired().HasColumnName("address");
            builder.Property(o => o.DeliveryLatitude).HasColumnName("delivery_latitude");
            builder.Property(o => o.DeliveryLongitude).HasColumnName("delivery_longitude");
            builder.Property(o => o.Cost).IsRequired().HasColumnName("cost");
            builder.Property(o => o.Details).HasColumnName("details");
            builder.Property(o => o.Comment).HasColumnName("comment");
            builder.Property(o => o.CardNumber).HasMaxLength(19).HasColumnName("card_number");
            builder.Property(o => o.RouteSummaryJson).HasColumnName("route_summary_json");
            builder.Property(o => o.TotalDistanceKm).HasColumnName("total_distance_km");
            builder.Property(o => o.EstimatedDeliveryMinutes).HasColumnName("estimated_delivery_minutes");
            builder.Property(o => o.CreatedAt).IsRequired().HasColumnName("created_at");
            builder.Property(o => o.UpdatedAt).IsRequired().HasColumnName("updated_at");

            builder.HasOne(o => o.User)
                   .WithMany()
                   .HasForeignKey(o => o.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(o => o.RestaurantParts)
                   .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
