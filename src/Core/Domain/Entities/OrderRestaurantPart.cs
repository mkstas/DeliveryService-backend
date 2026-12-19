using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    public class OrderRestaurantPart : BaseEntity
    {
        public Guid OrderId { get; private init; }
        public Guid RestaurantId { get; private init; }
        public Guid? RestaurantAddressId { get; private set; }
        public string Status { get; private set; }

        public Order Order { get; private init; } = null!;
        public Restaurant Restaurant { get; private init; } = null!;
        public RestaurantAddress? RestaurantAddress { get; private set; }

        private readonly List<OrderItem> _items = [];
        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

        [JsonConstructor]
        private OrderRestaurantPart(Guid orderId, Guid restaurantId, Guid? restaurantAddressId, string status)
        {
            OrderId = orderId;
            RestaurantId = restaurantId;
            RestaurantAddressId = restaurantAddressId;
            Status = status;
        }

        public static OrderRestaurantPart Create(Guid orderId, Guid restaurantId, string status)
        {
            ValidationHelper.CheckNotNullOrEmpty(status, nameof(status));
            return new(orderId, restaurantId, null, status);
        }

        public void ChangeStatus(string newStatus)
        {
            ValidationHelper.CheckNotNullOrEmpty(newStatus, nameof(newStatus));
            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AssignRestaurantAddress(Guid restaurantAddressId)
        {
            RestaurantAddressId = restaurantAddressId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddItem(OrderItem item)
        {
            _items.Add(item);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
