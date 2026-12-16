using Domain.Entities;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    internal static class IngredientSeeder
    {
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
