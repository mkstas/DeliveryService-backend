using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents assign order part address request.
    /// </summary>
    public record AssignOrderPartAddressRequest(
        [Required(ErrorMessage = "Restaurant address id is required.")]
        Guid RestaurantAddressId);
}
