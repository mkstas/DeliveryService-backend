using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents a restaurant within the system.
    /// </summary>
    public class Restaurant : BaseEntity
    {
        /// <summary>
        /// The name of the restaurant.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// The image URL of the restaurant, if any.
        /// </summary>
        public string? ImageUrl { get; private set; } = null;

        private readonly List<User> _users = [];
        /// <summary>
        /// The users associated with the restaurant.
        /// </summary>
        public IReadOnlyList<User> Users => _users.AsReadOnly();

        private readonly List<RestaurantAddress> _addresses = [];
        /// <summary>
        /// The addresses of the restaurant.
        /// </summary>
        public IReadOnlyList<RestaurantAddress> Addresses => _addresses.AsReadOnly();

        /// <summary>
        /// Initializes a new instance of the <see cref="Restaurant"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="imageUrl">The image url.</param>
        [JsonConstructor]
        private Restaurant(string name, string? imageUrl)
        {
            Name = name;
            ImageUrl = imageUrl;
        }

        /// <summary>
        /// Creates a new <see cref="Restaurant"/> instance.
        /// </summary>
        public static Restaurant Create(string name, string? imageUrl = null)
        {
            ValidationHelper.CheckNotNullOrEmpty(name, nameof(name));

            return new(name, imageUrl);
        }

        /// <summary>
        /// Changes the name of the restaurant.
        /// </summary>
        public void ChangeName(string newName)
        {
            ValidationHelper.CheckNotNullOrEmpty(newName, nameof(newName));

            Name = newName;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes the image URL of the restaurant.
        /// </summary>
        public void ChangeImageUrl(string? newImageUrl)
        {
            ImageUrl = newImageUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a user to the restaurant.
        /// </summary>
        public void AddUser(User user)
        {
            _users.Add(user);
            user.AssignToRestaurant(Id);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Removes a user from the restaurant.
        /// </summary>
        public void RemoveUser(User user)
        {
            _users.Remove(user);
            user.RemoveFromRestaurant();
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds an address to the restaurant.
        /// </summary>
        public void AddAddress(string address, double latitude, double longitude)
        {
            var restaurantAddress = RestaurantAddress.Create(Id, address, latitude, longitude);
            _addresses.Add(restaurantAddress);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Removes an address from the restaurant.
        /// </summary>
        public void RemoveAddress(RestaurantAddress address)
        {
            _addresses.Remove(address);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
