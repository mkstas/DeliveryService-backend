namespace Application.DTOs.Ingredients
{
    /// <summary>
    /// Represents ingredient response.
    /// </summary>
    /// <param name="Id">The id.</param>
    /// <param name="Name">The name.</param>
    public record IngredientResponse(Guid Id, string Name);
}
