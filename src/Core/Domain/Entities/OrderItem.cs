using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderRestaurantPartId { get; private init; }
        public Guid DishId { get; private init; }
        public string DishName { get; private init; }
        public decimal UnitPrice { get; private init; }
        public int Quantity { get; private init; }

        public OrderRestaurantPart OrderRestaurantPart { get; private init; } = null!;

        [JsonConstructor]
        private OrderItem(Guid orderRestaurantPartId, Guid dishId, string dishName, decimal unitPrice, int quantity)
        {
            OrderRestaurantPartId = orderRestaurantPartId;
            DishId = dishId;
            DishName = dishName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public static OrderItem Create(Guid orderRestaurantPartId, Guid dishId, string dishName, decimal unitPrice, int quantity)
        {
            ValidationHelper.CheckNotNullOrEmpty(dishName, nameof(dishName));
            ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            return new(orderRestaurantPartId, dishId, dishName, unitPrice, quantity);
        }
    }
}
