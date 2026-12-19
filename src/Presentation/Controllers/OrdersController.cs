using Application.Abstractions.Services;
using Application.Common;
using Application.DTOs.Common;
using Application.DTOs.Orders;
using Domain.Abstractions.Permissions;
using Infrastructure.AuthService.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Extensions;

namespace Presentation.Controllers
{
    /// <summary>
    /// Provides endpoints for managing orders.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class OrdersController(IOrderService orderService, IRestaurantService restaurantService) : ControllerBase
    {
        [HttpPost]
        [HasPermission(Permissions.Orders.Create)]
        public async Task<ActionResult> CreateOrderAsync([FromBody] CreateOrderRequest request)
        {
            await orderService.CreateOrderAsync(User.GetCurrentId(), request);
            return Created();
        }

        [HttpGet]
        [HasPermission(Permissions.Orders.Read)]
        public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetOrdersAsync()
        {
            return Ok(await orderService.GetOrdersAsync());
        }

        [HttpGet("page")]
        [HasPermission(Permissions.Orders.Read)]
        public async Task<ActionResult<PagedResponse<OrderResponse>>> GetOrdersPageAsync([FromQuery] PaginationQuery pagination)
        {
            var orders = await orderService.GetOrdersAsync();
            return Ok(orders.ToPaged(pagination));
        }

        [HttpGet("client")]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetMyOrdersAsync()
        {
            return Ok(await orderService.GetOrdersByUserAsync(User.GetCurrentId()));
        }

        [HttpGet("me")]
        [HasPermission(Permissions.Orders.Read)]
        public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetMyRestaurantOrdersAsync()
        {
            var restaurant = await restaurantService.GetUserRestaurantAsync(User.GetCurrentId());
            return Ok(await orderService.GetOrdersByRestaurantAsync(User.GetCurrentId(), restaurant.Id));
        }

        [HttpGet("me/page")]
        [HasPermission(Permissions.Orders.Read)]
        public async Task<ActionResult<PagedResponse<OrderResponse>>> GetMyRestaurantOrdersPageAsync([FromQuery] PaginationQuery pagination)
        {
            var restaurant = await restaurantService.GetUserRestaurantAsync(User.GetCurrentId());
            var orders = await orderService.GetOrdersByRestaurantAsync(User.GetCurrentId(), restaurant.Id);
            return Ok(orders.ToPaged(pagination));
        }

        [HttpGet("{orderId:guid}")]
        [HasPermission(Permissions.Orders.Read)]
        public async Task<ActionResult<OrderResponse>> GetOrderById([FromRoute] Guid orderId)
        {
            return Ok(await orderService.GetOrderByIdAsync(orderId));
        }

        [HttpPatch("{orderId:guid}/parts/{partId:guid}/status")]
        [HasPermission(Permissions.Orders.UpdateStatus)]
        public async Task<ActionResult> UpdateOrderPartStatusAsync(
            [FromRoute] Guid orderId,
            [FromRoute] Guid partId,
            [FromBody] UpdateOrderPartStatusRequest request)
        {
            await orderService.UpdateOrderPartStatusAsync(orderId, partId, User.GetCurrentId(), request);
            return Ok();
        }

        [HttpPatch("{orderId:guid}/parts/{partId:guid}/address")]
        [HasPermission(Permissions.Orders.UpdateStatus)]
        public async Task<ActionResult> AssignOrderPartAddressAsync(
            [FromRoute] Guid orderId,
            [FromRoute] Guid partId,
            [FromBody] AssignOrderPartAddressRequest request)
        {
            await orderService.AssignOrderPartAddressAsync(orderId, partId, User.GetCurrentId(), request);
            return Ok();
        }

        [HttpPatch("{orderId:guid}/status")]
        [HasPermission(Permissions.Orders.Update)]
        public async Task<ActionResult> UpdateOrderStatusAsync(
            [FromRoute] Guid orderId,
            [FromBody] UpdateOrderStatusRequest request)
        {
            await orderService.UpdateOrderStatusAsync(orderId, request);
            return Ok();
        }

        [HttpPut("{orderId:guid}")]
        [HasPermission(Permissions.Orders.Update)]
        public async Task<ActionResult> UpdateOrderAsync(
            [FromRoute] Guid orderId,
            [FromBody] UpdateOrderRequest request)
        {
            await orderService.UpdateOrderAsync(orderId, request);
            return Ok();
        }

        [HttpDelete("{orderId:guid}")]
        [HasPermission(Permissions.Orders.Delete)]
        public async Task<ActionResult> RemoveOrderAsync([FromRoute] Guid orderId)
        {
            await orderService.RemoveOrderAsync(orderId);
            return NoContent();
        }
    }
}
