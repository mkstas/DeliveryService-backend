using Application.Abstractions.Cache;
using Application.Abstractions.Services;
using Application.Abstractions.Storage;
using Application.DTOs.Restaurants;
using Domain.Abstractions.Permissions;
using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    /// <summary>
    /// Implementation of <see cref="IRestaurantService"/>.
    /// </summary>
    internal class RestaurantService(
        IRestaurantRepository restaurantRepository,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        ICacheService cacheService,
        IStorageService storageService) : IRestaurantService
    {
        /// <summary>
        /// Creates restaurant async.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateRestaurantAsync(CreateRestaurantRequest request)
        {
            await restaurantRepository.CreateRestaurantAsync(Restaurant.Create(request.Name, request.ImageUrl));
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Gets restaurants async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns>A task containing the i read only list<restaurant response>.</returns>
        public async Task<IReadOnlyList<RestaurantResponse>> GetRestaurantsAsync(string? search = null)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var cachedResponse = await cacheService.GetAsync<IReadOnlyList<RestaurantResponse>>(CacheKeys.Restaurants.All);

                if (cachedResponse is not null)
                    return cachedResponse;

                var restaurants = await restaurantRepository.GetRestaurantsAsync();

                IReadOnlyList<RestaurantResponse> response = [.. restaurants.Select(MapToRestaurantResponse)];

                await cacheService.SetAsync(CacheKeys.Restaurants.All, response, TimeSpan.FromHours(12));

                return response;
            }

            var filteredRestaurants = await restaurantRepository.GetRestaurantsAsync(search);

            return [.. filteredRestaurants.Select(MapToRestaurantResponse)];
        }

        /// <summary>
        /// Gets restaurant by id async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <returns>A task containing the restaurant response.</returns>
        public async Task<RestaurantResponse> GetRestaurantByIdAsync(Guid restaurantId)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            return MapToRestaurantResponse(restaurant);
        }

        /// <summary>
        /// Gets user restaurant async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A task containing the restaurant response.</returns>
        public async Task<RestaurantResponse> GetUserRestaurantAsync(Guid userId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            return MapToRestaurantResponse(restaurant);
        }

        /// <summary>
        /// Updates user restaurant async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateUserRestaurantAsync(Guid userId, UpdateRestaurantRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            restaurant.ChangeName(request.Name);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Adds user restaurant address async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddUserRestaurantAddressAsync(Guid userId, UpdateRestaurantAddressRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            restaurant.AddAddress(request.Address, request.Latitude, request.Longitude);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Updates user restaurant address async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="addressId">The address id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateUserRestaurantAddressAsync(Guid userId, Guid addressId, UpdateRestaurantAddressRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            var address = restaurant.Addresses.FirstOrDefault(a => a.Id == addressId)
                ?? throw new NotFoundException<RestaurantAddress>(addressId);

            address.ChangeAddress(request.Address);
            address.ChangeCoordinates(request.Latitude, request.Longitude);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Removes user restaurant address async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="addressId">The address id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveUserRestaurantAddressAsync(Guid userId, Guid addressId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(userId)
                ?? throw new NotFoundException<Restaurant>(userId);

            var address = restaurant.Addresses.FirstOrDefault(a => a.Id == addressId)
                ?? throw new NotFoundException<RestaurantAddress>(addressId);

            restaurant.RemoveAddress(address);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Updates restaurant async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateRestaurantAsync(Guid restaurantId, UpdateRestaurantRequest request)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            restaurant.ChangeName(request.Name);
            restaurant.ChangeImageUrl(request.ImageUrl);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Adds restaurant user async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddRestaurantUserAsync(Guid restaurantId, AddRestaurantUserRequest request)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var user = await userRepository.GetUserByEmailAsync(request.EmailAddress)
                ?? throw new ConflictException<User>(request.EmailAddress);

            if (user.RestaurantId is not null && user.RestaurantId != restaurant.Id)
                throw new ConflictException<User>(request.EmailAddress);

            var managerRole = await roleRepository.GetRoleByNameAsync(RoleNames.Manager)
                ?? throw new InvalidOperationException("Cannot assign manager role.");

            if (!user.Roles.Any(r => r.Id == managerRole.Id))
                user.AddRole(managerRole);

            restaurant.AddUser(user);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await userRepository.UpdateUserAsync(user);

            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
            await cacheService.RemoveAsync(CacheKeys.Users.All);
        }

        /// <summary>
        /// Removes restaurant user async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="userId">The user id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveRestaurantUserAsync(Guid restaurantId, Guid userId)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var user = await userRepository.GetUserByIdAsync(userId)
                ?? throw new NotFoundException<User>(userId);

            if (user.RestaurantId != restaurant.Id)
                throw new NotFoundException<User>(userId);

            var managerRole = await roleRepository.GetRoleByNameAsync(RoleNames.Manager);
            if (managerRole is not null)
            {
                var assignedRole = user.Roles.FirstOrDefault(r => r.Id == managerRole.Id);
                if (assignedRole is not null)
                    user.RemoveRole(assignedRole);
            }

            restaurant.RemoveUser(user);

            await userRepository.UpdateUserAsync(user);

            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
            await cacheService.RemoveAsync(CacheKeys.Users.All);
        }

        /// <summary>
        /// Adds restaurant address async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddRestaurantAddressAsync(Guid restaurantId, AddRestaurantAddressRequest request)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            restaurant.AddAddress(request.Address, request.Latitude, request.Longitude);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Removes restaurant address async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="addressId">The address id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveRestaurantAddressAsync(Guid restaurantId, Guid addressId)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var address = restaurant.Addresses.FirstOrDefault(a => a.Id == addressId)
                ?? throw new NotFoundException<RestaurantAddress>(addressId);

            restaurant.RemoveAddress(address);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Updates restaurant address async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="addressId">The address id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateRestaurantAddressAsync(Guid restaurantId, Guid addressId, UpdateRestaurantAddressRequest request)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var address = restaurant.Addresses.FirstOrDefault(a => a.Id == addressId)
                ?? throw new NotFoundException<RestaurantAddress>(addressId);

            address.ChangeAddress(request.Address);
            address.ChangeCoordinates(request.Latitude, request.Longitude);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }

        /// <summary>
        /// Maps to restaurant response.
        /// </summary>
        /// <param name="restaurant">The restaurant.</param>
        /// <returns>The restaurant response.</returns>
        private static RestaurantResponse MapToRestaurantResponse(Restaurant restaurant)
        {
            return new RestaurantResponse(
                restaurant.Id,
                restaurant.Name,
                restaurant.ImageUrl,
                [.. restaurant.Addresses.Select(a => new RestaurantAddressResponse(a.Id, a.Address, a.Latitude, a.Longitude))],
                [.. restaurant.Users.Select(u => new RestaurantUserResponse(u.Id, u.EmailAddress, u.Name, u.ImageUrl))]);
        }

        /// <summary>
        /// Uploads restaurant image async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="stream">The stream.</param>
        /// <param name="contentType">The content type.</param>
        /// <param name="extension">The extension.</param>
        /// <returns>A task containing the string.</returns>
        public async Task<string> UploadRestaurantImageAsync(Guid restaurantId, Stream stream, string contentType, string extension)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            var newImageName = $"restaurant-{Guid.NewGuid()}{extension}";
            var previousImageName = restaurant.ImageUrl;

            await storageService.UploadFileAsync(newImageName, stream, contentType);

            restaurant.ChangeImageUrl(newImageName);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);

            if (previousImageName is not null && previousImageName != newImageName)
            {
                await storageService.DeleteFileAsync(previousImageName);
            }

            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);

            return newImageName;
        }

        /// <summary>
        /// Gets restaurant image async.
        /// </summary>
        /// <param name="Stream">The stream.</param>
        /// <param name="imageName">The image name.</param>
        /// <returns>A task containing the (stream stream, string content type).</returns>
        public async Task<(Stream Stream, string ContentType)> GetRestaurantImageAsync(string imageName)
        {
            return await storageService.DownloadFileAsync(imageName);
        }

        /// <summary>
        /// Removes restaurant image async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveRestaurantImageAsync(Guid restaurantId)
        {
            var restaurant = await restaurantRepository.GetRestaurantByIdAsync(restaurantId)
                ?? throw new NotFoundException<Restaurant>(restaurantId);

            if (restaurant.ImageUrl is null)
            {
                return;
            }

            var imageKey = restaurant.ImageUrl;

            restaurant.ChangeImageUrl(null);

            await restaurantRepository.UpdateRestaurantAsync(restaurant);
            await storageService.DeleteFileAsync(imageKey);
            await cacheService.RemoveAsync(CacheKeys.Restaurants.All);
        }
    }
}
