using Application.Abstractions.Services;
using Application.Common;
using Application.DTOs.Common;
using Application.DTOs.Users;
using Domain.Abstractions.Permissions;
using Infrastructure.AuthService.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Extensions;

namespace Presentation.Controllers
{
    /// <summary>
    /// Provides endpoints for managing users.
    /// </summary>
    /// <param name="userService">The user service.</param>
    [ApiController]
    [Route("[controller]")]
    public class UsersController(IUserService userService) : ControllerBase
    {
        /// <summary>
        /// Retrieves all users, optionally filtered by email address.
        /// </summary>
        /// <param name="search">Optional substring to match against the email address.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response with all matching users.</returns>
        [HttpGet]
        [HasPermission(Permissions.Users.Read)]
        public async Task<ActionResult<IReadOnlyList<UserResponse>>> GetUsersAsync([FromQuery] string? search)
        {
            var users = await userService.GetUsersAsync(search);

            return Ok(users);
        }

        /// <summary>
        /// Gets users page async.
        /// </summary>
        /// <param name="search">The search.</param>
        /// <param name="pagination">The pagination.</param>
        /// <returns>A task containing the action result<paged response<user response>>.</returns>
        [HttpGet("page")]
        [HasPermission(Permissions.Users.Read)]
        public async Task<ActionResult<PagedResponse<UserResponse>>> GetUsersPageAsync(
            [FromQuery] string? search,
            [FromQuery] PaginationQuery pagination)
        {
            var users = await userService.GetUsersAsync(search);

            return Ok(users.ToPaged(pagination));
        }

        /// <summary>
        /// Creates a new user.
        /// </summary>
        /// <param name="request">The user creation request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>201 Created</c> response.</returns>
        [HttpPost]
        [HasPermission(Permissions.Users.Create)]
        public async Task<ActionResult> CreateUserAsync([FromBody] CreateUserRequest request)
        {
            await userService.CreateUserByAdminAsync(request);

            return Created();
        }

        /// <summary>
        /// Retrieves the current user.
        /// </summary>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response with the current user.</returns>
        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<UserResponse>> GetMeAsync()
        {
            var user = await userService.GetUserByIdAsync(User.GetCurrentId());

            return Ok(user);
        }

        /// <summary>
        /// Updates the current user.
        /// </summary>
        /// <param name="request">The user update request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response.</returns>
        [HttpPatch("me")]
        [Authorize]
        public async Task<ActionResult> UpdateMeAsync([FromBody] UpdateUserRequest request)
        {
            await userService.UpdateUserAsync(User.GetCurrentId(), request);

            return Ok();
        }

        /// <summary>
        /// Sends a confirmation code to a new email address of the current user.
        /// </summary>
        /// <param name="request">The email address change request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response.</returns>
        [HttpPost("me/email/request")]
        [Authorize]
        public async Task<IActionResult> RequestEmailChangeAsync([FromBody] RequestEmailChangeRequest request)
        {
            await userService.RequestEmailChangeAsync(User.GetCurrentId(), request);

            return Ok();
        }

        /// <summary>
        /// Confirms the email address change of the current user.
        /// </summary>
        /// <param name="request">The email address change confirmation request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response.</returns>
        [HttpPost("me/email/confirm")]
        [Authorize]
        public async Task<IActionResult> ConfirmEmailChangeAsync([FromBody] ConfirmEmailChangeRequest request)
        {
            await userService.ConfirmEmailChangeAsync(User.GetCurrentId(), request);

            return Ok();
        }

        /// <summary>
        /// Sends a confirmation code to the email address of the current user before changing the password.
        /// </summary>
        /// <param name="request">The password change request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response.</returns>
        [HttpPost("me/password/request")]
        [Authorize]
        public async Task<IActionResult> RequestPasswordChangeAsync([FromBody] RequestPasswordChangeRequest request)
        {
            await userService.RequestPasswordChangeAsync(User.GetCurrentId(), request);

            return Ok();
        }

        /// <summary>
        /// Confirms the password change of the current user.
        /// </summary>
        /// <param name="request">The password change confirmation request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>200 OK</c> response.</returns>
        [HttpPost("me/password/confirm")]
        [Authorize]
        public async Task<IActionResult> ConfirmPasswordChangeAsync([FromBody] ConfirmPasswordChangeRequest request)
        {
            await userService.ConfirmPasswordChangeAsync(User.GetCurrentId(), request);

            return Ok();
        }

        /// <summary>
        /// Adds a role to a user.
        /// </summary>
        /// <param name="request">The user role assignment request.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>201 Created</c> response.</returns>
        [HttpPost("roles")]
        [HasPermission(Permissions.Users.Update)]
        public async Task<IActionResult> AddUserRoleAsync([FromBody] AddUserRoleRequest request)
        {
            await userService.AddUserRoleAsync(request.UserId, request.RoleId);

            return Created();
        }

        /// <summary>
        /// Removes a role from a user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="roleId">The role identifier.</param>
        /// <returns>A task that represents the asynchronous operation. The result contains a <c>204 No Content</c> response.</returns>
        [HttpDelete("{userId:guid}/roles/{roleId:guid}")]
        [HasPermission(Permissions.Users.Update)]
        public async Task<IActionResult> RemoveUserRoleAsync(
            [FromRoute] Guid userId,
            [FromRoute] Guid roleId)
        {
            await userService.RemoveUserRoleAsync(userId, roleId);

            return NoContent();
        }
    }
}

