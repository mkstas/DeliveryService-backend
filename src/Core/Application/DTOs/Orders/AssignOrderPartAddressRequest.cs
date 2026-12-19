using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    public record AssignOrderPartAddressRequest(
        [Required(ErrorMessage = "Restaurant address id is required.")]
        Guid RestaurantAddressId);
}
