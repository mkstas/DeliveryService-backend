using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Ingredients
{
    /// <summary>
    /// Represents update ingredient request.
    /// </summary>
    public record UpdateIngredientRequest(
        [Required(ErrorMessage = "Name is required.")]
        string Name);
}
