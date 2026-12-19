using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents the data required to create a new order.
    /// </summary>
    public record CreateOrderRequest(
        [Required(ErrorMessage = "Status is required.")]
        string Status,

        [Required(ErrorMessage = "Address is required.")]
        string Address,

        [Range(-90, 90, ErrorMessage = "Delivery latitude is invalid.")]
        double DeliveryLatitude,

        [Range(-180, 180, ErrorMessage = "Delivery longitude is invalid.")]
        double DeliveryLongitude,

        [Required(ErrorMessage = "Card number is required.")]
        [RegularExpression("^[0-9]{16}$", ErrorMessage = "Card number must consist of exactly 16 digits.")]
        string CardNumber,

        decimal Cost,
        IReadOnlyList<OrderDish>? Details = null,
        string? Comment = null);
}
