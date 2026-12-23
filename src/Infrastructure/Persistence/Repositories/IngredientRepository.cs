using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Provides data access for ingredient entities.
    /// </summary>
    internal class IngredientRepository(PersistenceDbContext context) : IIngredientRepository
    {
        /// <summary>
        /// Creates ingredient async.
        /// </summary>
        /// <param name="ingredient">The ingredient.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateIngredientAsync(Ingredient ingredient)
        {
            context.Ingredients.Add(ingredient);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
            {
                throw new ConflictException<Ingredient>(ingredient.Name);
            }
        }

        /// <summary>
        /// Gets ingredient by id async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <returns>A task containing the ingredient.</returns>
        public async Task<Ingredient?> GetIngredientByIdAsync(Guid ingredientId)
        {
            return await context.Ingredients.FirstOrDefaultAsync(i => i.Id == ingredientId);
        }

        /// <summary>
        /// Gets ingredients async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns>A task containing the list<ingredient>.</returns>
        public async Task<List<Ingredient>> GetIngredientsAsync(string? search = null)
        {
            var query = context.Ingredients.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = search.Trim().ToLower();
                query = query.Where(i => i.Name.ToLower().Contains(pattern));
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Updates ingredient async.
        /// </summary>
        /// <param name="ingredient">The ingredient.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateIngredientAsync(Ingredient ingredient)
        {
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsUniqueConstraintViolation())
            {
                throw new ConflictException<Ingredient>(ingredient.Name);
            }
        }

        /// <summary>
        /// Removes ingredient async.
        /// </summary>
        /// <param name="ingredient">The ingredient.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveIngredientAsync(Ingredient ingredient)
        {
            context.Ingredients.Remove(ingredient);

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.IsForeignKeyViolation())
            {
                throw new DeleteConstraintException<Ingredient>(ingredient.Id);
            }
        }
    }
}
