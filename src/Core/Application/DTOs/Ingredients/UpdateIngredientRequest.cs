using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Ingredients
{
    public record UpdateIngredientRequest(
        [Required(ErrorMessage = "Name is required.")]
        string Name);
}
