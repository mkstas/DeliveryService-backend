using Domain.Abstractions.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// Provides dependency injection for the persistence services.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers persistence dependencies.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to register the persistence dependencies.</param>
        /// <param name="configuration">The <see cref="IConfiguration"/> to get connection string.</param>
        /// <returns>The same service collection for fluent method chaining.</returns>
        public static IServiceCollection AddPersistenceService(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(nameof(PersistenceDbContext))
                ?? throw new InvalidOperationException($"{nameof(PersistenceDbContext)} connection string not configured.");

            services.AddDbContext<PersistenceDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<IPermissionRepository, PermissionRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRestaurantRepository, RestaurantRepository>();
            services.AddScoped<ICategoryRespository, CategoryRespository>();
            services.AddScoped<IIngredientRepository, IngredientRepository>();
            services.AddScoped<ISpecificationRespository, SpecificationRespository>();
            services.AddScoped<IDishRepository, DishRepository>();
            services.AddScoped<IIngredientRepository, IngredientRepository>();
            services.AddScoped<IDishSpecificationRepository, DishSpecificationRepository>();
            services.AddScoped<ICartItemRepository, CartItemRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}
