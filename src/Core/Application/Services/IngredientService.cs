using Application.Abstractions.Cache;
using Application.Abstractions.Services;
using Application.DTOs.Ingredients;
using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    /// <summary>
    /// Represents ingredient service.
    /// </summary>
    internal class IngredientService(
        IIngredientRepository ingredientRepository,
        ICacheService cacheService) : IIngredientService
    {
        /// <summary>
        /// Creates ingredient async.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateIngredientAsync(CreateIngredientRequest request)
        {
            await ingredientRepository.CreateIngredientAsync(Ingredient.Create(request.Name));
            await cacheService.RemoveAsync(CacheKeys.Ingredients.All);
        }

        /// <summary>
        /// Gets ingredients async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns>A task containing the i read only list<ingredient response>.</returns>
        public async Task<IReadOnlyList<IngredientResponse>> GetIngredientsAsync(string? search = null)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var cachedResponse = await cacheService.GetAsync<IReadOnlyList<IngredientResponse>>(CacheKeys.Ingredients.All);

                if (cachedResponse is not null)
                    return cachedResponse;

                var ingredients = await ingredientRepository.GetIngredientsAsync();

                IReadOnlyList<IngredientResponse> response = [.. ingredients.Select(i => new IngredientResponse(i.Id, i.Name))];

                await cacheService.SetAsync(CacheKeys.Ingredients.All, response, TimeSpan.FromDays(14));

                return response;
            }

            var filteredIngredients = await ingredientRepository.GetIngredientsAsync(search);

            return [.. filteredIngredients.Select(i => new IngredientResponse(i.Id, i.Name))];
        }

        /// <summary>
        /// Gets ingredient by id async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <returns>A task containing the ingredient response.</returns>
        public async Task<IngredientResponse> GetIngredientByIdAsync(Guid ingredientId)
        {
            var ingredient = await ingredientRepository.GetIngredientByIdAsync(ingredientId)
                ?? throw new NotFoundException<Ingredient>(ingredientId);

            return new IngredientResponse(ingredient.Id, ingredient.Name);
        }

        /// <summary>
        /// Updates ingredient async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateIngredientAsync(Guid ingredientId, UpdateIngredientRequest request)
        {
            var ingredient = await ingredientRepository.GetIngredientByIdAsync(ingredientId)
                ?? throw new NotFoundException<Ingredient>(ingredientId);

            ingredient.ChangeName(request.Name);

            await ingredientRepository.UpdateIngredientAsync(ingredient);
            await cacheService.RemoveAsync(CacheKeys.Ingredients.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Removes ingredient async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveIngredientAsync(Guid ingredientId)
        {
            var ingredient = await ingredientRepository.GetIngredientByIdAsync(ingredientId)
                ?? throw new NotFoundException<Ingredient>(ingredientId);

            await ingredientRepository.RemoveIngredientAsync(ingredient);
            await cacheService.RemoveAsync(CacheKeys.Ingredients.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }
    }
}
