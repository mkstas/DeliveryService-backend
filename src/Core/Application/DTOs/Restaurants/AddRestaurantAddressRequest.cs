using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Restaurants
{
    /// <summary>
    /// Represents the data required to add an address to a restaurant.
    /// </summary>
    public record AddRestaurantAddressRequest(
        [Required(ErrorMessage = "Restaurant id is required.")]
        Guid RestaurantId,

        [Required(ErrorMessage = "Address is required.")]
        string Address,

        [Range(-90, 90)]
        double Latitude,

        [Range(-180, 180)]
        double Longitude);
}
