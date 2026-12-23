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

        /// <summary>
        /// Gets the delivery latitude.
        /// </summary>
        public double? DeliveryLatitude { get; private set; }
        /// <summary>
        /// Gets the delivery longitude.
        /// </summary>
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

        /// <summary>
        /// Gets the route summary json.
        /// </summary>
        public string? RouteSummaryJson { get; private set; }
        /// <summary>
        /// Gets the total distance km.
        /// </summary>
        public decimal? TotalDistanceKm { get; private set; }
        /// <summary>
        /// Gets the estimated delivery minutes.
        /// </summary>
        public int? EstimatedDeliveryMinutes { get; private set; }

        /// <summary>
        /// The user who placed the order.
        /// </summary>
        public User User { get; private init; } = null!;

        private readonly List<OrderRestaurantPart> _restaurantParts = [];
        /// <summary>
        /// Gets the restaurant parts.
        /// </summary>
        public IReadOnlyList<OrderRestaurantPart> RestaurantParts => _restaurantParts.AsReadOnly();

        /// <summary>
        /// Initializes a new instance of the <see cref="Order"/> class.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="status">The status.</param>
        /// <param name="address">The address.</param>
        /// <param name="deliveryLatitude">The delivery latitude.</param>
        /// <param name="deliveryLongitude">The delivery longitude.</param>
        /// <param name="cost">The cost.</param>
        /// <param name="details">The details.</param>
        /// <param name="comment">The comment.</param>
        /// <param name="cardNumber">The card number.</param>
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
        /// Changes address.
        /// </summary>
        /// <param name="newAddress">The new address.</param>
        public void ChangeAddress(string newAddress)
        {
            ValidationHelper.CheckNotNullOrEmpty(newAddress, nameof(newAddress));

            Address = newAddress;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes delivery coordinates.
        /// </summary>
        /// <param name="latitude">The latitude.</param>
        /// <param name="longitude">The longitude.</param>
        public void ChangeDeliveryCoordinates(double? latitude, double? longitude)
        {
            ValidateCoordinates(latitude, longitude);
            DeliveryLatitude = latitude;
            DeliveryLongitude = longitude;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes cost.
        /// </summary>
        /// <param name="newCost">The new cost.</param>
        public void ChangeCost(decimal newCost)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(newCost);

            Cost = newCost;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes details.
        /// </summary>
        /// <param name="newDetails">The new details.</param>
        public void ChangeDetails(string? newDetails)
        {
            Details = newDetails;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes comment.
        /// </summary>
        /// <param name="newComment">The new comment.</param>
        public void ChangeComment(string? newComment)
        {
            Comment = newComment;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes card number.
        /// </summary>
        /// <param name="newCardNumber">The new card number.</param>
        public void ChangeCardNumber(string? newCardNumber)
        {
            CardNumber = newCardNumber is null ? null : MaskCardNumber(newCardNumber);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Sets route.
        /// </summary>
        /// <param name="routeSummaryJson">The route summary json.</param>
        /// <param name="totalDistanceKm">The total distance km.</param>
        /// <param name="estimatedDeliveryMinutes">The estimated delivery minutes.</param>
        public void SetRoute(string? routeSummaryJson, decimal? totalDistanceKm, int? estimatedDeliveryMinutes)
        {
            RouteSummaryJson = routeSummaryJson;
            TotalDistanceKm = totalDistanceKm;
            EstimatedDeliveryMinutes = estimatedDeliveryMinutes;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds restaurant part.
        /// </summary>
        /// <param name="part">The part.</param>
        public void AddRestaurantPart(OrderRestaurantPart part)
        {
            _restaurantParts.Add(part);
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Validates coordinates.
        /// </summary>
        /// <param name="latitude">The latitude.</param>
        /// <param name="longitude">The longitude.</param>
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
