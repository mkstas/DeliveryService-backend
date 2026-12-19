using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    public record UpdateOrderPartStatusRequest(
        [Required(ErrorMessage = "Status is required.")]
        string Status);
}
