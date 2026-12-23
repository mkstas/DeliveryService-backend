using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents order item.
    /// </summary>
    public class OrderItem : BaseEntity
    {
        /// <summary>
        /// Gets the order restaurant part id.
        /// </summary>
        public Guid OrderRestaurantPartId { get; private init; }
        /// <summary>
        /// Gets the dish id.
        /// </summary>
        public Guid DishId { get; private init; }
        /// <summary>
        /// Gets the dish name.
        /// </summary>
        public string DishName { get; private init; }
        /// <summary>
        /// Gets the unit price.
        /// </summary>
        public decimal UnitPrice { get; private init; }
        /// <summary>
        /// Gets the quantity.
        /// </summary>
        public int Quantity { get; private init; }

        /// <summary>
        /// Gets the order restaurant part.
        /// </summary>
        public OrderRestaurantPart OrderRestaurantPart { get; private init; } = null!;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderItem"/> class.
        /// </summary>
        /// <param name="orderRestaurantPartId">The order restaurant part id.</param>
        /// <param name="dishId">The dish id.</param>
        /// <param name="dishName">The dish name.</param>
        /// <param name="unitPrice">The unit price.</param>
        /// <param name="quantity">The quantity.</param>
        [JsonConstructor]
        private OrderItem(Guid orderRestaurantPartId, Guid dishId, string dishName, decimal unitPrice, int quantity)
        {
            OrderRestaurantPartId = orderRestaurantPartId;
            DishId = dishId;
            DishName = dishName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        /// <summary>
        /// Creates the value.
        /// </summary>
        /// <param name="orderRestaurantPartId">The order restaurant part id.</param>
        /// <param name="dishId">The dish id.</param>
        /// <param name="dishName">The dish name.</param>
        /// <param name="unitPrice">The unit price.</param>
        /// <param name="quantity">The quantity.</param>
        /// <returns>The order item.</returns>
        public static OrderItem Create(Guid orderRestaurantPartId, Guid dishId, string dishName, decimal unitPrice, int quantity)
        {
            ValidationHelper.CheckNotNullOrEmpty(dishName, nameof(dishName));
            ArgumentOutOfRangeException.ThrowIfNegative(unitPrice);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
            return new(orderRestaurantPartId, dishId, dishName, unitPrice, quantity);
        }
    }
}
