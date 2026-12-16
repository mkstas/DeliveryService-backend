using Domain.Entities;

namespace Domain.Abstractions.Repositories
{
    public interface IIngredientRepository
    {
        Task CreateIngredientAsync(Ingredient ingredient);

        Task<Ingredient?> GetIngredientByIdAsync(Guid ingredientId);

        Task<List<Ingredient>> GetIngredientsAsync(string? search = null);

        Task UpdateIngredientAsync(Ingredient ingredient);

        Task RemoveIngredientAsync(Ingredient ingredient);
    }
}
