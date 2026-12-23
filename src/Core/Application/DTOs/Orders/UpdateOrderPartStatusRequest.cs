using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents update order part status request.
    /// </summary>
    public record UpdateOrderPartStatusRequest(
        [Required(ErrorMessage = "Status is required.")]
        string Status);
}
