using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Ingredients
{
    /// <summary>
    /// Represents create ingredient request.
    /// </summary>
    public record CreateIngredientRequest(
        [Required(ErrorMessage = "Name is required.")]
        string Name);
}
