using Application.Abstractions.Services;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    /// <summary>
    /// Provides dependency injection for the application services.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers application dependencies.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to register the application dependencies.</param>
        /// <returns>The same service collection for fluent method chaining.</returns>
        public static IServiceCollection AddApplicationService(
            this IServiceCollection services)
        {
            services.AddScoped<IPermissionService, PermissionService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRestaurantService, RestaurantService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IIngredientService, IngredientService>();
            services.AddScoped<ISpecificationService, SpecificationService>();
            services.AddScoped<IDishService, DishService>();
            services.AddScoped<IDishSpecificationService, DishSpecificationService>();
            services.AddScoped<ICartItemService, CartItemService>();
            services.AddScoped<IOrderService, OrderService>();

            return services;
        }
    }
}
