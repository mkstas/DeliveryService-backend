using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    internal class IngredientRepository(PersistenceDbContext context) : IIngredientRepository
    {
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

        public async Task<Ingredient?> GetIngredientByIdAsync(Guid ingredientId)
        {
            return await context.Ingredients.FirstOrDefaultAsync(i => i.Id == ingredientId);
        }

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
