using Application.DTOs.Ingredients;

namespace Application.Abstractions.Services
{
    /// <summary>
    /// Defines contract for ingredient service.
    /// </summary>
    public interface IIngredientService
    {
        Task CreateIngredientAsync(CreateIngredientRequest request);

        Task<IReadOnlyList<IngredientResponse>> GetIngredientsAsync(string? search = null);

        Task<IngredientResponse> GetIngredientByIdAsync(Guid ingredientId);

        Task UpdateIngredientAsync(Guid ingredientId, UpdateIngredientRequest request);

        Task RemoveIngredientAsync(Guid ingredientId);
    }
}
