using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Dishes
{
    /// <summary>
    /// Represents optional filters for querying dishes.
    /// </summary>
    public sealed class DishFilterQuery : IValidatableObject
    {
        /// <summary>
        /// Gets the search.
        /// </summary>
        public string? Search { get; set; }

        /// <summary>
        /// Gets the min price.
        /// </summary>
        public decimal? MinPrice { get; set; }

        /// <summary>
        /// Gets the max price.
        /// </summary>
        public decimal? MaxPrice { get; set; }

        /// <summary>
        /// Gets the category id.
        /// </summary>
        public Guid? CategoryId { get; set; }

        /// <summary>
        /// Gets the restaurant ids.
        /// </summary>
        public List<Guid>? RestaurantIds { get; set; }

        /// <summary>
        /// Gets the ingredient ids.
        /// </summary>
        public List<Guid>? IngredientIds { get; set; }

        /// <summary>
        /// Gets a value indicating whether is empty.
        /// </summary>
        public bool IsEmpty =>
            string.IsNullOrWhiteSpace(Search) &&
            MinPrice is null &&
            MaxPrice is null &&
            CategoryId is null &&
            (RestaurantIds is null || RestaurantIds.Count == 0) &&
            (IngredientIds is null || IngredientIds.Count == 0);

        /// <summary>
        /// Validates.
        /// </summary>
        /// <param name="validationContext">The validation context.</param>
        /// <returns>The i enumerable validation result.</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (MinPrice is < 0)
                yield return new ValidationResult("Minimum price cannot be negative.", [nameof(MinPrice)]);

            if (MaxPrice is < 0)
                yield return new ValidationResult("Maximum price cannot be negative.", [nameof(MaxPrice)]);

            if (MinPrice is not null && MaxPrice is not null && MinPrice > MaxPrice)
                yield return new ValidationResult(
                    "Minimum price cannot be greater than maximum price.",
                    [nameof(MinPrice), nameof(MaxPrice)]);
        }
    }
}
