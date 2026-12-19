using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Restaurants
{
    /// <summary>
    /// Represents the data required to update a restaurant address.
    /// </summary>
    public record UpdateRestaurantAddressRequest(
        [Required(ErrorMessage = "Address is required.")]
        string Address,

        [Range(-90, 90)]
        double Latitude,

        [Range(-180, 180)]
        double Longitude);
}
