using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents order restaurant part.
    /// </summary>
    public class OrderRestaurantPart : BaseEntity
    {
        /// <summary>
        /// Gets the order id.
        /// </summary>
        public Guid OrderId { get; private init; }
        /// <summary>
        /// Gets the restaurant id.
        /// </summary>
        public Guid RestaurantId { get; private init; }
        /// <summary>
        /// Gets the restaurant address id.
        /// </summary>
        public Guid? RestaurantAddressId { get; private set; }
        /// <summary>
        /// Gets the status.
        /// </summary>
        public string Status { get; private set; }

        /// <summary>
        /// Gets the order.
        /// </summary>
        public Order Order { get; private init; } = null!;
        /// <summary>
        /// Gets the restaurant.
        /// </summary>
        public Restaurant Restaurant { get; private init; } = null!;
        /// <summary>
        /// Gets the restaurant address.
        /// </summary>
        public RestaurantAddress? RestaurantAddress { get; private set; }

        private readonly List<OrderItem> _items = [];
        /// <summary>
        /// Gets the items.
        /// </summary>
        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderRestaurantPart"/> class.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="restaurantAddressId">The restaurant address id.</param>
        /// <param name="status">The status.</param>
        [JsonConstructor]
        private OrderRestaurantPart(Guid orderId, Guid restaurantId, Guid? restaurantAddressId, string status)
        {
            OrderId = orderId;
            RestaurantId = restaurantId;
            RestaurantAddressId = restaurantAddressId;
            Status = status;
        }

        /// <summary>
        /// Creates the value.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <param name="status">The status.</param>
        /// <returns>The order restaurant part.</returns>
        public static OrderRestaurantPart Create(Guid orderId, Guid restaurantId, string status)
        {
            ValidationHelper.CheckNotNullOrEmpty(status, nameof(status));
            return new(orderId, restaurantId, null, status);
        }

        /// <summary>
        /// Changes status.
        /// </summary>
        /// <param name="newStatus">The new status.</param>
        public void ChangeStatus(string newStatus)
        {
            ValidationHelper.CheckNotNullOrEmpty(newStatus, nameof(newStatus));
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Assigns restaurant address.
        /// </summary>
        /// <param name="restaurantAddressId">The restaurant address id.</param>
        public void AssignRestaurantAddress(Guid restaurantAddressId)
        {
            RestaurantAddressId = restaurantAddressId;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds item.
        /// </summary>
        /// <param name="item">The item.</param>
        public void AddItem(OrderItem item)
        {
            _items.Add(item);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
