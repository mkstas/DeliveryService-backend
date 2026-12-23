using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Provides data access for dish entities.
    /// </summary>
    internal class DishRepository(PersistenceDbContext context) : IDishRepository
    {
        /// <summary>
        /// Creates dish async.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateDishAsync(Dish dish)
        {
            context.Dishes.Add(dish);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Gets dishes async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="categoryId">The category id.</param>
        /// <param name="minPrice">The min price.</param>
        /// <param name="maxPrice">The max price.</param>
        /// <param name="restaurantIds">The restaurant ids.</param>
        /// <param name="ingredientIds">The ingredient ids.</param>
        /// <returns>A task containing the list<dish>.</returns>
        public async Task<List<Dish>> GetDishesAsync(
            string? search = null,
            Guid? restaurantId = null,
            Guid? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            IReadOnlyCollection<Guid>? restaurantIds = null,
            IReadOnlyCollection<Guid>? ingredientIds = null)
        {
            var query = context.Dishes
                .Include(d => d.Restaurant)
                .Include(d => d.Category)
                .Include(d => d.Specifications)
                .Include(d => d.Ingredients)
                    .ThenInclude(di => di.Ingredient)
                .AsQueryable();

            if (restaurantId is not null)
            {
                query = query.Where(d => d.RestaurantId == restaurantId);
            }

            if (restaurantIds is { Count: > 0 })
            {
                query = query.Where(d => restaurantIds.Contains(d.RestaurantId));
            }

            if (categoryId is not null)
            {
                query = query.Where(d => d.CategoryId == categoryId);
            }

            if (minPrice is { } minimumPrice)
            {
                query = query.Where(d => d.Price >= minimumPrice);
            }

            if (maxPrice is { } maximumPrice)
            {
                query = query.Where(d => d.Price <= maximumPrice);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = search.Trim().ToLower();
                query = query.Where(d => d.Name.ToLower().Contains(pattern));
            }

            if (ingredientIds is { Count: > 0 })
            {
                query = query.Where(d => d.Ingredients.Count(di => ingredientIds.Contains(di.IngredientId)) == ingredientIds.Count);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Gets dish by id async.
        /// </summary>
        /// <param name="dishId">The dish id.</param>
        /// <returns>A task containing the dish.</returns>
        public async Task<Dish?> GetDishByIdAsync(Guid dishId)
        {
            return await context.Dishes
                .Include(d => d.Restaurant)
                .Include(d => d.Category)
                .Include(d => d.Specifications)
                .Include(d => d.Ingredients)
                    .ThenInclude(di => di.Ingredient)
                .FirstOrDefaultAsync(d => d.Id == dishId);
        }

        /// <summary>
        /// Updates dish async.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateDishAsync(Dish dish)
        {
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Removes dish async.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveDishAsync(Dish dish)
        {
            context.Dishes.Remove(dish);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsForeignKeyViolation())
            {
                throw new DeleteConstraintException<Dish>(dish.Id);
            }
        }

        /// <summary>
        /// Adds dish ingredient async.
        /// </summary>
        /// <param name="dishIngredient">The dish ingredient.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddDishIngredientAsync(DishIngredient dishIngredient)
        {
            // Add explicitly so EF treats the entity as new (INSERT) instead of relying on
            // change tracking of the dish navigation, which produced an UPDATE.
            context.DishIngredients.Add(dishIngredient);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
            {
                throw new ConflictException<DishIngredient>(dishIngredient.IngredientId.ToString());
            }
        }

        /// <summary>
        /// Removes dish ingredient async.
        /// </summary>
        /// <param name="dishIngredient">The dish ingredient.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveDishIngredientAsync(DishIngredient dishIngredient)
        {
            context.DishIngredients.Remove(dishIngredient);
            await context.SaveChangesAsync();
        }
    }
}
