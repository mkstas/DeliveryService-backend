using Application.Abstractions.Cache;
using Application.Abstractions.Services;
using Application.Abstractions.Storage;
using Application.DTOs.Dishes;
using Application.DTOs.DishSpecifications;
using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    /// <summary>
    /// Provides dish operations.
    /// </summary>
    internal class DishService(
        IDishRepository dishRepository,
        IRestaurantRepository restaurantRepository,
        ICategoryRespository categoryRespository,
        IIngredientRepository ingredientRepository,
        ICacheService cacheService,
        IStorageService storageService) : IDishService
    {
        /// <summary>
        /// Creates dish async.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateDishAsync(CreateDishRequest request)
        {
            _ = await restaurantRepository.GetRestaurantByIdAsync(request.RestaurantId)
                ?? throw new NotFoundException<Restaurant>(request.RestaurantId);

            _ = await categoryRespository.GetCategoryByIdAsync(request.CategoryId)
                ?? throw new NotFoundException<Category>(request.CategoryId);

            await dishRepository.CreateDishAsync(Dish.Create(
                request.RestaurantId,
                request.CategoryId,
                request.Name,
                request.Price,
                request.Description,
                request.ImageUrl));

            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Gets dishes async.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>A task containing the i read only list<dish response>.</returns>
        public async Task<IReadOnlyList<DishResponse>> GetDishesAsync(DishFilterQuery? filter = null)
        {
            filter ??= new DishFilterQuery();

            if (filter.IsEmpty)
            {
                var cachedResponse = await cacheService.GetAsync<IReadOnlyList<DishResponse>>(CacheKeys.Dishes.All);

                if (cachedResponse is not null)
                    return cachedResponse;

                var dishes = await dishRepository.GetDishesAsync();

                IReadOnlyList<DishResponse> response = [.. dishes.Select(MapToDishResponse)];

                await cacheService.SetAsync(CacheKeys.Dishes.All, response, TimeSpan.FromDays(14));

                return response;
            }

            var restaurantIds = filter.RestaurantIds?.Where(id => id != Guid.Empty).Distinct().ToList();
            var ingredientIds = filter.IngredientIds?.Where(id => id != Guid.Empty).Distinct().ToList();

            var filteredDishes = await dishRepository.GetDishesAsync(
                filter.Search,
                categoryId: filter.CategoryId,
                minPrice: filter.MinPrice,
                maxPrice: filter.MaxPrice,
                restaurantIds: restaurantIds,
                ingredientIds: ingredientIds);

            return [.. filteredDishes.Select(MapToDishResponse)];
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<DishResponse>> GetDishesByRestaurantAsync(Guid restaurantId, string? search = null)
        {
            _ = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var dishes = await dishRepository.GetDishesAsync(search, restaurantId);

            return [.. dishes.Select(MapToDishResponse)];
        }

        /// <inheritdoc />
        public async Task<DishResponse> CreateUserDishAsync(Guid userId, CreateDishRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            _ = await categoryRespository.GetCategoryByIdAsync(request.CategoryId)
                ?? throw new NotFoundException<Category>(request.CategoryId);

            var dish = Dish.Create(
                restaurant.Id,
                request.CategoryId,
                request.Name,
                request.Price,
                request.Description,
                request.ImageUrl);

            await dishRepository.CreateDishAsync(dish);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);

            return MapToDishResponse(dish);
        }

        /// <inheritdoc />
        public async Task<Guid> EnsureUserOwnsDishAsync(Guid userId, Guid dishId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            if (dish.RestaurantId != restaurant.Id)
                throw new NotFoundException<Dish>(dishId);

            return dish.Id;
        }

        /// <summary>
        /// Gets dish by id async.
        /// </summary>
        /// <param name="dishId">The dish id.</param>
        /// <returns>A task containing the dish response.</returns>
        public async Task<DishResponse> GetDishByIdAsync(Guid dishId)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            return MapToDishResponse(dish);
        }

        /// <summary>
        /// Updates dish async.
        /// </summary>
        /// <param name="dishId">The dish id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateDishAsync(Guid dishId, UpdateDishRequest request)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            dish.ChangeName(request.Name);
            dish.ChangePrice(request.Price);
            dish.ChangeDescription(request.Description);
            dish.ChangeImageUrl(request.ImageUrl);

            await dishRepository.UpdateDishAsync(dish);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Removes dish async.
        /// </summary>
        /// <param name="dishId">The dish id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveDishAsync(Guid dishId)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            await dishRepository.RemoveDishAsync(dish);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Maps to dish response.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <returns>The dish response.</returns>
        private static DishResponse MapToDishResponse(Dish dish)
        {
            return new DishResponse(
                dish.Id,
                dish.RestaurantId,
                dish.CategoryId,
                dish.Name,
                dish.Price,
                dish.Description,
                dish.ImageUrl,
                [.. dish.Specifications.Select(MapToDishSpecificationResponse)],
                [.. dish.Ingredients.Select(MapToDishIngredientResponse)]);
        }

        /// <summary>
        /// Maps to dish ingredient response.
        /// </summary>
        /// <param name="dishIngredient">The dish ingredient.</param>
        /// <returns>The dish ingredient response.</returns>
        private static DishIngredientResponse MapToDishIngredientResponse(DishIngredient dishIngredient)
        {
            return new DishIngredientResponse(
                dishIngredient.Id,
                dishIngredient.IngredientId,
                dishIngredient.Ingredient.Name);
        }

        /// <summary>
        /// Maps to dish specification response.
        /// </summary>
        /// <param name="specification">The specification.</param>
        /// <returns>The dish specification response.</returns>
        private static DishSpecificationResponse MapToDishSpecificationResponse(DishSpecification specification)
        {
            return new DishSpecificationResponse(
                specification.Id,
                specification.DishId,
                specification.SpecificationId,
                specification.Value);
        }

        /// <inheritdoc />
        public async Task<string> UploadDishImageAsync(Guid dishId, Stream stream, string contentType, string extension)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            var newImageName = $"dish-{Guid.NewGuid()}{extension}";
            var previousImageName = dish.ImageUrl;

            await storageService.UploadFileAsync(newImageName, stream, contentType);

            dish.ChangeImageUrl(newImageName);

            await dishRepository.UpdateDishAsync(dish);

            if (previousImageName is not null && previousImageName != newImageName)
            {
                await storageService.DeleteFileAsync(previousImageName);
            }

            await cacheService.RemoveAsync(CacheKeys.Dishes.All);

            return newImageName;
        }

        /// <inheritdoc />
        public async Task<(Stream Stream, string ContentType)> GetDishImageAsync(string imageName)
        {
            return await storageService.DownloadFileAsync(imageName);
        }

        /// <inheritdoc />
        public async Task RemoveDishImageAsync(Guid dishId)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            if (dish.ImageUrl is null)
            {
                return;
            }

            var imageKey = dish.ImageUrl;

            dish.ChangeImageUrl(null);

            await dishRepository.UpdateDishAsync(dish);
            await storageService.DeleteFileAsync(imageKey);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <inheritdoc />
        public async Task AddDishIngredientAsync(Guid dishId, AddDishIngredientRequest request)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            await AddIngredientToDishAsync(dish, request);
        }

        /// <inheritdoc />
        public async Task RemoveDishIngredientAsync(Guid dishId, Guid dishIngredientId)
        {
            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            await RemoveIngredientFromDishAsync(dish, dishIngredientId);
        }

        /// <inheritdoc />
        public async Task AddUserDishIngredientAsync(Guid userId, Guid dishId, AddDishIngredientRequest request)
        {
            var dish = await GetUserDishAsync(userId, dishId);

            await AddIngredientToDishAsync(dish, request);
        }

        /// <inheritdoc />
        public async Task RemoveUserDishIngredientAsync(Guid userId, Guid dishId, Guid dishIngredientId)
        {
            var dish = await GetUserDishAsync(userId, dishId);

            await RemoveIngredientFromDishAsync(dish, dishIngredientId);
        }

        /// <summary>
        /// Gets user dish async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="dishId">The dish id.</param>
        /// <returns>A task containing the dish.</returns>
        private async Task<Dish> GetUserDishAsync(Guid userId, Guid dishId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            var dish = await dishRepository.GetDishByIdAsync(dishId)
                ?? throw new NotFoundException<Dish>(dishId);

            if (dish.RestaurantId != restaurant.Id)
                throw new NotFoundException<Dish>(dishId);

            return dish;
        }

        /// <summary>
        /// Adds ingredient to dish async.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task AddIngredientToDishAsync(Dish dish, AddDishIngredientRequest request)
        {
            var ingredient = await ingredientRepository.GetIngredientByIdAsync(request.IngredientId)
                ?? throw new NotFoundException<Ingredient>(request.IngredientId);

            if (dish.Ingredients.Any(di => di.IngredientId == ingredient.Id))
                throw new ConflictException<DishIngredient>(ingredient.Name);

            await dishRepository.AddDishIngredientAsync(DishIngredient.Create(dish.Id, ingredient.Id));
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Removes ingredient from dish async.
        /// </summary>
        /// <param name="dish">The dish.</param>
        /// <param name="dishIngredientId">The dish ingredient id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task RemoveIngredientFromDishAsync(Dish dish, Guid dishIngredientId)
        {
            var dishIngredient = dish.Ingredients.FirstOrDefault(di => di.Id == dishIngredientId)
                ?? throw new NotFoundException<DishIngredient>(dishIngredientId);

            await dishRepository.RemoveDishIngredientAsync(dishIngredient);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }
    }
}
