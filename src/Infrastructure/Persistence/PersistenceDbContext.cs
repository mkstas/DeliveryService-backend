using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// Represents the database context.
    /// </summary>
    public class PersistenceDbContext(DbContextOptions<PersistenceDbContext> options) : DbContext(options)
    {
        /// <summary>
        /// Gets the permissions.
        /// </summary>
        public DbSet<Permission> Permissions { get; init; }
        /// <summary>
        /// Gets the roles.
        /// </summary>
        public DbSet<Role> Roles { get; init; }
        /// <summary>
        /// Gets the users.
        /// </summary>
        public DbSet<User> Users { get; init; }
        /// <summary>
        /// Gets the restaurants.
        /// </summary>
        public DbSet<Restaurant> Restaurants { get; init; }
        /// <summary>
        /// Gets the restaurant addresses.
        /// </summary>
        public DbSet<RestaurantAddress> RestaurantAddresses { get; init; }
        /// <summary>
        /// Gets the categories.
        /// </summary>
        public DbSet<Category> Categories { get; init; }
        /// <summary>
        /// Gets the specifications.
        /// </summary>
        public DbSet<Specification> Specifications { get; init; }
        /// <summary>
        /// Gets the ingredients.
        /// </summary>
        public DbSet<Ingredient> Ingredients { get;  init; }
        /// <summary>
        /// Gets the dishes.
        /// </summary>
        public DbSet<Dish> Dishes { get; init; }
        /// <summary>
        /// Gets the dish specifications.
        /// </summary>
        public DbSet<DishSpecification> DishSpecifications { get; init; }
        /// <summary>
        /// Gets the dish ingredients.
        /// </summary>
        public DbSet<DishIngredient> DishIngredients { get; init; }
        /// <summary>
        /// Gets the cart items.
        /// </summary>
        public DbSet<CartItem> CartItems { get; init; }
        /// <summary>
        /// Gets the orders.
        /// </summary>
        public DbSet<Order> Orders { get; init; }
        /// <summary>
        /// Gets the order restaurant parts.
        /// </summary>
        public DbSet<OrderRestaurantPart> OrderRestaurantParts { get; init; }
        /// <summary>
        /// Gets the order items.
        /// </summary>
        public DbSet<OrderItem> OrderItems { get; init; }

        /// <summary>
        /// Performs the on model creating operation.
        /// </summary>
        /// <param name="modelBuilder">The model builder.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PersistenceDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
