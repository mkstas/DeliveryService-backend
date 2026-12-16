using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Ingredients
{
    public record CreateIngredientRequest(
        [Required(ErrorMessage = "Name is required.")]
        string Name);
}
