using System.Text.Json.Serialization;
using Domain.Abstractions;
using Domain.Helpers;

namespace Domain.Entities
{
    /// <summary>
    /// Represents an order placed by a user.
    /// </summary>
    public class Order : BaseEntity
    {
        /// <summary>
        /// The mask prefix used for masked card numbers.
        /// </summary>
        private const string CARD_NUMBER_MASK_PREFIX = "**** **** **** ";

        /// <summary>
        /// The number of digits in a card number.
        /// </summary>
        public const int CARD_NUMBER_DIGITS = 16;

        /// <summary>
        /// The identifier of the user who placed the order.
        /// </summary>
        public Guid UserId { get; private init; }

        /// <summary>
        /// The status of the order.
        /// </summary>
        public string Status { get; private set; }

        /// <summary>
        /// The delivery address of the order.
        /// </summary>
        public string Address { get; private set; }

        public double? DeliveryLatitude { get; private set; }
        public double? DeliveryLongitude { get; private set; }

        /// <summary>
        /// The total cost of the order.
        /// </summary>
        public decimal Cost { get; private set; }

        /// <summary>
        /// The additional order details, if any.
        /// </summary>
        public string? Details { get; private set; }

        /// <summary>
        /// The comment left by the user, if any.
        /// </summary>
        public string? Comment { get; private set; }

        /// <summary>
        /// The masked card number used to pay for the order, if any.
        /// Only the last four digits are stored.
        /// </summary>
        public string? CardNumber { get; private set; }

        public string? RouteSummaryJson { get; private set; }
        public decimal? TotalDistanceKm { get; private set; }
        public int? EstimatedDeliveryMinutes { get; private set; }

        /// <summary>
        /// The user who placed the order.
        /// </summary>
        public User User { get; private init; } = null!;

        private readonly List<OrderRestaurantPart> _restaurantParts = [];
        public IReadOnlyList<OrderRestaurantPart> RestaurantParts => _restaurantParts.AsReadOnly();

        [JsonConstructor]
        private Order(Guid userId, string status, string address, double? deliveryLatitude, double? deliveryLongitude, decimal cost, string? details, string? comment, string? cardNumber)
        {
            UserId = userId;
            Status = status;
            Address = address;
            DeliveryLatitude = deliveryLatitude;
            DeliveryLongitude = deliveryLongitude;
            Cost = cost;
            Details = details;
            Comment = comment;
            CardNumber = cardNumber;
        }

        /// <summary>
        /// Creates a new <see cref="Order"/> instance.
        /// </summary>
        public static Order Create(Guid userId, string status, string address, double? deliveryLatitude, double? deliveryLongitude, decimal cost, string? details = null, string? comment = null, string? cardNumber = null)
        {
            ValidationHelper.CheckNotNullOrEmpty(status, nameof(status));
            ValidationHelper.CheckNotNullOrEmpty(address, nameof(address));
            ArgumentOutOfRangeException.ThrowIfNegative(cost);
            ValidateCoordinates(deliveryLatitude, deliveryLongitude);

            var maskedCardNumber = cardNumber is null ? null : MaskCardNumber(cardNumber);

            return new(userId, status, address, deliveryLatitude, deliveryLongitude, cost, details, comment, maskedCardNumber);
        }

        /// <summary>
        /// Masks the specified card number, keeping only the last four digits.
        /// </summary>
        public static string MaskCardNumber(string cardNumber)
        {
            ValidationHelper.CheckNotNullOrEmpty(cardNumber, nameof(cardNumber));

            var digits = new string([.. cardNumber.Where(char.IsDigit)]);

            if (digits.Length != CARD_NUMBER_DIGITS)
            {
                throw new ArgumentException($"Card number must consist of exactly {CARD_NUMBER_DIGITS} digits.", nameof(cardNumber));
            }

            return $"{CARD_NUMBER_MASK_PREFIX}{digits[^4..]}";
        }

        public void ChangeStatus(string newStatus)
        {
            ValidationHelper.CheckNotNullOrEmpty(newStatus, nameof(newStatus));

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeAddress(string newAddress)
        {
            ValidationHelper.CheckNotNullOrEmpty(newAddress, nameof(newAddress));

            Address = newAddress;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeDeliveryCoordinates(double? latitude, double? longitude)
        {
            ValidateCoordinates(latitude, longitude);
            DeliveryLatitude = latitude;
            DeliveryLongitude = longitude;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeCost(decimal newCost)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(newCost);

            Cost = newCost;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeDetails(string? newDetails)
        {
            Details = newDetails;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeComment(string? newComment)
        {
            Comment = newComment;
            UpdatedAt = DateTime.UtcNow;
        }

        public void ChangeCardNumber(string? newCardNumber)
        {
            CardNumber = newCardNumber is null ? null : MaskCardNumber(newCardNumber);
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetRoute(string? routeSummaryJson, decimal? totalDistanceKm, int? estimatedDeliveryMinutes)
        {
            RouteSummaryJson = routeSummaryJson;
            TotalDistanceKm = totalDistanceKm;
            EstimatedDeliveryMinutes = estimatedDeliveryMinutes;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddRestaurantPart(OrderRestaurantPart part)
        {
            _restaurantParts.Add(part);
            UpdatedAt = DateTime.UtcNow;
        }

        private static void ValidateCoordinates(double? latitude, double? longitude)
        {
            if (latitude is null && longitude is null) return;
            if (latitude is null || longitude is null) throw new ArgumentException("Delivery coordinates must be provided together.");
            if (double.IsNaN(latitude.Value) || double.IsInfinity(latitude.Value) || latitude.Value < -90 || latitude.Value > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude));
            if (double.IsNaN(longitude.Value) || double.IsInfinity(longitude.Value) || longitude.Value < -180 || longitude.Value > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude));
        }
    }
}
