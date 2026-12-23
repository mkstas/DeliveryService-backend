using Application.Abstractions.Services;
using Application.Common;
using Application.DTOs.Ingredients;
using Application.DTOs.Common;
using Domain.Abstractions.Permissions;
using Infrastructure.AuthService.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    /// <summary>
    /// Provides API endpoints for ingredients.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class IngredientsController(IIngredientService ingredientService) : ControllerBase
    {
        /// <summary>
        /// Creates ingredient async.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>A task containing the action result.</returns>
        [HttpPost]
        [HasPermission(Permissions.Ingredients.Create)]
        public async Task<ActionResult> CreateIngredientAsync([FromBody] CreateIngredientRequest request)
        {
            await ingredientService.CreateIngredientAsync(request);

            return Created();
        }

        /// <summary>
        /// Gets ingredients async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <returns>A task containing the action result<i read only list<ingredient response>>.</returns>
        [HttpGet]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetIngredientsAsync([FromQuery] string? search)
        {
            var ingredients = await ingredientService.GetIngredientsAsync(search);

            return Ok(ingredients);
        }

        /// <summary>
        /// Gets catalog ingredients async.
        /// </summary>
        /// <returns>A task containing the action result<i read only list<ingredient response>>.</returns>
        [HttpGet("catalog")]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetCatalogIngredientsAsync()
        {
            var ingredients = await ingredientService.GetIngredientsAsync();

            return Ok(ingredients);
        }

        /// <summary>
        /// Gets ingredients page async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <param name="pagination">The pagination.</param>
        /// <returns>A task containing the action result<paged response<ingredient response>>.</returns>
        [HttpGet("page")]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<PagedResponse<IngredientResponse>>> GetIngredientsPageAsync(
            [FromQuery] string? search,
            [FromQuery] PaginationQuery pagination)
        {
            var ingredients = await ingredientService.GetIngredientsAsync(search);

            return Ok(ingredients.ToPaged(pagination));
        }

        /// <summary>
        /// Gets ingredient by id.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <returns>A task containing the action result<ingredient response>.</returns>
        [HttpGet("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<IngredientResponse>> GetIngredientById([FromRoute] Guid ingredientId)
        {
            var ingredient = await ingredientService.GetIngredientByIdAsync(ingredientId);

            return Ok(ingredient);
        }

        /// <summary>
        /// Updates ingredient async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task containing the action result.</returns>
        [HttpPut("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Update)]
        public async Task<ActionResult> UpdateIngredientAsync(
            [FromRoute] Guid ingredientId,
            [FromBody] UpdateIngredientRequest request)
        {
            await ingredientService.UpdateIngredientAsync(ingredientId, request);

            return Ok();
        }

        /// <summary>
        /// Removes ingredient async.
        /// </summary>
        /// <param name="ingredientId">The ingredient id.</param>
        /// <returns>A task containing the action result.</returns>
        [HttpDelete("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Delete)]
        public async Task<ActionResult> RemoveIngredientAsync([FromRoute] Guid ingredientId)
        {
            await ingredientService.RemoveIngredientAsync(ingredientId);

            return NoContent();
        }
    }
}
