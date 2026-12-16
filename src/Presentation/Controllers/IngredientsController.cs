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
    [ApiController]
    [Route("[controller]")]
    public class IngredientsController(IIngredientService ingredientService) : ControllerBase
    {
        [HttpPost]
        [HasPermission(Permissions.Ingredients.Create)]
        public async Task<ActionResult> CreateIngredientAsync([FromBody] CreateIngredientRequest request)
        {
            await ingredientService.CreateIngredientAsync(request);

            return Created();
        }

        [HttpGet]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetIngredientsAsync([FromQuery] string? search)
        {
            var ingredients = await ingredientService.GetIngredientsAsync(search);

            return Ok(ingredients);
        }

        [HttpGet("catalog")]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<IngredientResponse>>> GetCatalogIngredientsAsync()
        {
            var ingredients = await ingredientService.GetIngredientsAsync();

            return Ok(ingredients);
        }

        [HttpGet("page")]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<PagedResponse<IngredientResponse>>> GetIngredientsPageAsync(
            [FromQuery] string? search,
            [FromQuery] PaginationQuery pagination)
        {
            var ingredients = await ingredientService.GetIngredientsAsync(search);

            return Ok(ingredients.ToPaged(pagination));
        }

        [HttpGet("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Read)]
        public async Task<ActionResult<IngredientResponse>> GetIngredientById([FromRoute] Guid ingredientId)
        {
            var ingredient = await ingredientService.GetIngredientByIdAsync(ingredientId);

            return Ok(ingredient);
        }

        [HttpPut("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Update)]
        public async Task<ActionResult> UpdateIngredientAsync(
            [FromRoute] Guid ingredientId,
            [FromBody] UpdateIngredientRequest request)
        {
            await ingredientService.UpdateIngredientAsync(ingredientId, request);

            return Ok();
        }

        [HttpDelete("{ingredientId:guid}")]
        [HasPermission(Permissions.Ingredients.Delete)]
        public async Task<ActionResult> RemoveIngredientAsync([FromRoute] Guid ingredientId)
        {
            await ingredientService.RemoveIngredientAsync(ingredientId);

            return NoContent();
        }
    }
}
