using Domain.Abstractions.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Provides data access for cart item entities.
    /// </summary>
    internal class CartItemRepository(PersistenceDbContext context) : ICartItemRepository
    {
        /// <summary>
        /// Creates cart item async.
        /// </summary>
        /// <param name="cartItem">The cart item.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateCartItemAsync(CartItem cartItem)
        {
            context.CartItems.Add(cartItem);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Gets cart items async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A task containing the list<cart item>.</returns>
        public async Task<List<CartItem>> GetCartItemsAsync(Guid userId)
        {
            return await context.CartItems
                .Include(ci => ci.Dish)
                    .ThenInclude(d => d.Restaurant)
                .Where(ci => ci.UserId == userId)
                .ToListAsync();
        }

        /// <summary>
        /// Gets cart item by id async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="cartItemId">The cart item id.</param>
        /// <returns>A task containing the cart item.</returns>
        public async Task<CartItem?> GetCartItemByIdAsync(Guid userId, Guid cartItemId)
        {
            return await context.CartItems
                .Include(ci => ci.Dish)
                    .ThenInclude(d => d.Restaurant)
                .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.Id == cartItemId);
        }

        /// <summary>
        /// Updates cart item async.
        /// </summary>
        /// <param name="cartItem">The cart item.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateCartItemAsync(CartItem cartItem)
        {
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Removes cart item async.
        /// </summary>
        /// <param name="cartItem">The cart item.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveCartItemAsync(CartItem cartItem)
        {
            context.CartItems.Remove(cartItem);
            await context.SaveChangesAsync();
        }
    }
}
