using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents an address of a restaurant within the system.
    /// </summary>
    public class RestaurantAddress : BaseEntity
    {
        /// <summary>
        /// The identifier of the restaurant this address belongs to.
        /// </summary>
        public Guid RestaurantId { get; init; }

        /// <summary>
        /// The address of the restaurant.
        /// </summary>
        public string Address { get; private set; }

        public double Latitude { get; private set; }

        public double Longitude { get; private set; }

        /// <summary>
        /// The restaurant this address belongs to.
        /// </summary>
        public Restaurant Restaurant { get; init; } = null!;

        [JsonConstructor]
        private RestaurantAddress(Guid restaurantId, string address, double latitude, double longitude)
        {
            RestaurantId = restaurantId;
            Address = address;
            Latitude = latitude;
            Longitude = longitude;
        }

        /// <summary>
        /// Creates a new <see cref="RestaurantAddress"/> instance.
        /// </summary>
        public static RestaurantAddress Create(Guid restaurantId, string address, double latitude, double longitude)
        {
            ValidationHelper.CheckNotNullOrEmpty(address, nameof(address));
            ValidateCoordinates(latitude, longitude);

            return new(restaurantId, address, latitude, longitude);
        }

        /// <summary>
        /// Changes the address of the restaurant.
        /// </summary>
        public void ChangeAddress(string newAddress)
        {
            ValidationHelper.CheckNotNullOrEmpty(newAddress, nameof(newAddress));

            Address = newAddress;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeCoordinates(double latitude, double longitude)
        {
            ValidateCoordinates(latitude, longitude);
            Latitude = latitude;
            Longitude = longitude;
            UpdatedAt = DateTime.UtcNow;
        }

        private static void ValidateCoordinates(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || double.IsInfinity(latitude) || latitude < -90 || latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude));
            if (double.IsNaN(longitude) || double.IsInfinity(longitude) || longitude < -180 || longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude));
        }
    }
}
