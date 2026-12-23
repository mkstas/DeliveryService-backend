using Application.Abstractions.Cache;
using Application.Abstractions.Services;
using Application.DTOs.DishSpecifications;
using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    /// <summary>
    /// Provides dish specification operations.
    /// </summary>
    internal class DishSpecificationService(
        IDishSpecificationRepository dishSpecificationRepository,
        IDishRepository dishRepository,
        ISpecificationRespository specificationRespository,
        IRestaurantRepository restaurantRepository,
        ICacheService cacheService) : IDishSpecificationService
    {
        /// <summary>
        /// Gets user restaurant id async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A task containing the guid.</returns>
        private async Task<Guid> GetUserRestaurantIdAsync(Guid userId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            return restaurant.Id;
        }

        /// <summary>
        /// Gets user dish specification async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="dishSpecificationId">The dish specification id.</param>
        /// <returns>A task containing the dish specification.</returns>
        private async Task<DishSpecification> GetUserDishSpecificationAsync(Guid userId, Guid dishSpecificationId)
        {
            var restaurantId = await GetUserRestaurantIdAsync(userId);

            var dishSpecification = await dishSpecificationRepository.GetDishSpecificationByIdAsync(dishSpecificationId)
                ?? throw new NotFoundException<DishSpecification>(dishSpecificationId);

            var dish = await dishRepository.GetDishByIdAsync(dishSpecification.DishId)
                ?? throw new NotFoundException<Dish>(dishSpecification.DishId);

            if (dish.RestaurantId != restaurantId)
                throw new NotFoundException<DishSpecification>(dishSpecificationId);

            return dishSpecification;
        }

        /// <inheritdoc />
        public async Task CreateUserDishSpecificationAsync(Guid userId, CreateDishSpecificationRequest request)
        {
            var restaurantId = await GetUserRestaurantIdAsync(userId);

            var dish = await dishRepository.GetDishByIdAsync(request.DishId)
                ?? throw new NotFoundException<Dish>(request.DishId);

            if (dish.RestaurantId != restaurantId)
                throw new NotFoundException<Dish>(request.DishId);

            _ = await specificationRespository.GetSpecificationByIdAsync(request.SpecificationId)
                ?? throw new NotFoundException<Specification>(request.SpecificationId);

            await dishSpecificationRepository.CreateDishSpecificationAsync(
                DishSpecification.Create(request.DishId, request.SpecificationId, request.Value));

            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <inheritdoc />
        public async Task UpdateUserDishSpecificationAsync(
            Guid userId,
            Guid dishSpecificationId,
            UpdateDishSpecificationRequest request)
        {
            var dishSpecification = await GetUserDishSpecificationAsync(userId, dishSpecificationId);

            dishSpecification.ChangeValue(request.Value);

            await dishSpecificationRepository.UpdateDishSpecificationAsync(dishSpecification);
            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <inheritdoc />
        public async Task RemoveUserDishSpecificationAsync(Guid userId, Guid dishSpecificationId)
        {
            var dishSpecification = await GetUserDishSpecificationAsync(userId, dishSpecificationId);

            await dishSpecificationRepository.RemoveDishSpecificationAsync(dishSpecification);
            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Creates dish specification async.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateDishSpecificationAsync(CreateDishSpecificationRequest request)
        {
            _ = await dishRepository.GetDishByIdAsync(request.DishId)
                ?? throw new NotFoundException<Dish>(request.DishId);

            _ = await specificationRespository.GetSpecificationByIdAsync(request.SpecificationId)
                ?? throw new NotFoundException<Specification>(request.SpecificationId);

            await dishSpecificationRepository.CreateDishSpecificationAsync(
                DishSpecification.Create(request.DishId, request.SpecificationId, request.Value));

            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Gets dish specifications async.
        /// </summary>
        /// <returns>A task containing the i read only list<dish specification response>.</returns>
        public async Task<IReadOnlyList<DishSpecificationResponse>> GetDishSpecificationsAsync()
        {
            var cachedResponse = await cacheService.GetAsync<IReadOnlyList<DishSpecificationResponse>>(CacheKeys.DishSpecifications.All);

            if (cachedResponse is not null)
                return cachedResponse;

            var specifications = await dishSpecificationRepository.GetDishSpecificationsAsync();

            IReadOnlyList<DishSpecificationResponse> response = [.. specifications.Select(MapToResponse)];

            await cacheService.SetAsync(CacheKeys.DishSpecifications.All, response, TimeSpan.FromDays(14));

            return response;
        }

        /// <summary>
        /// Gets dish specification by id async.
        /// </summary>
        /// <param name="dishSpecificationId">The dish specification id.</param>
        /// <returns>A task containing the dish specification response.</returns>
        public async Task<DishSpecificationResponse> GetDishSpecificationByIdAsync(Guid dishSpecificationId)
        {
            var specification = await dishSpecificationRepository.GetDishSpecificationByIdAsync(dishSpecificationId)
                ?? throw new NotFoundException<DishSpecification>(dishSpecificationId);

            return MapToResponse(specification);
        }

        /// <summary>
        /// Updates dish specification async.
        /// </summary>
        /// <param name="dishSpecificationId">The dish specification id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateDishSpecificationAsync(Guid dishSpecificationId, UpdateDishSpecificationRequest request)
        {
            var specification = await dishSpecificationRepository.GetDishSpecificationByIdAsync(dishSpecificationId)
                ?? throw new NotFoundException<DishSpecification>(dishSpecificationId);

            specification.ChangeValue(request.Value);

            await dishSpecificationRepository.UpdateDishSpecificationAsync(specification);
            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Removes dish specification async.
        /// </summary>
        /// <param name="dishSpecificationId">The dish specification id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveDishSpecificationAsync(Guid dishSpecificationId)
        {
            var specification = await dishSpecificationRepository.GetDishSpecificationByIdAsync(dishSpecificationId)
                ?? throw new NotFoundException<DishSpecification>(dishSpecificationId);

            await dishSpecificationRepository.RemoveDishSpecificationAsync(specification);
            await cacheService.RemoveAsync(CacheKeys.DishSpecifications.All);
            await cacheService.RemoveAsync(CacheKeys.Dishes.All);
        }

        /// <summary>
        /// Maps to response.
        /// </summary>
        /// <param name="specification">The specification.</param>
        /// <returns>The dish specification response.</returns>
        private static DishSpecificationResponse MapToResponse(DishSpecification specification)
        {
            return new DishSpecificationResponse(
                specification.Id,
                specification.DishId,
                specification.SpecificationId,
                specification.Value);
        }
    }
}
