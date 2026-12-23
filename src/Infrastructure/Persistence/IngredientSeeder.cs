using Domain.Entities;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    /// <summary>
    /// Seeds ingredient data.
    /// </summary>
    internal static class IngredientSeeder
    {
        /// <summary>
        /// Seeds async.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public static async Task SeedAsync(PersistenceDbContext context)
        {
            if (await context.Ingredients.AnyAsync())
                return;

            var ingredients = DemoDataCatalog.IngredientNames
                .Select(Ingredient.Create)
                .ToList();

            context.Ingredients.AddRange(ingredients);
            await context.SaveChangesAsync();
        }
    }
}
