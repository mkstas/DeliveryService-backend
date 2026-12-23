using Domain.Abstractions.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    /// <summary>
    /// Provides data access for order entities.
    /// </summary>
    internal class OrderRepository(PersistenceDbContext context) : IOrderRepository
    {
        /// <summary>
        /// Creates order async.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateOrderAsync(Order order)
        {
            context.Orders.Add(order);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Gets orders async.
        /// </summary>
        /// <returns>A task containing the list<order>.</returns>
        public async Task<List<Order>> GetOrdersAsync()
        {
            return await context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets orders with details async.
        /// </summary>
        /// <returns>A task containing the list<order>.</returns>
        public async Task<List<Order>> GetOrdersWithDetailsAsync()
        {
            return await OrdersWithDetails()
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets orders by user async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A task containing the list<order>.</returns>
        public async Task<List<Order>> GetOrdersByUserAsync(Guid userId)
        {
            return await OrdersWithDetails()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets orders by restaurant async.
        /// </summary>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <returns>A task containing the list<order>.</returns>
        public async Task<List<Order>> GetOrdersByRestaurantAsync(Guid restaurantId)
        {
            return await OrdersWithDetails()
                .Where(o => o.RestaurantParts.Any(p => p.RestaurantId == restaurantId))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets order by id async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <returns>A task containing the order.</returns>
        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            return await context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        /// <summary>
        /// Gets order by id with details async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <returns>A task containing the order.</returns>
        public async Task<Order?> GetOrderByIdWithDetailsAsync(Guid orderId)
        {
            return await OrdersWithDetails()
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        /// <summary>
        /// Updates order async.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateOrderAsync(Order order)
        {
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Removes order async.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveOrderAsync(Order order)
        {
            context.Orders.Remove(order);
            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Performs the orders with details operation.
        /// </summary>
        /// <returns>The i queryable order.</returns>
        private IQueryable<Order> OrdersWithDetails()
        {
            return context.Orders
                .Include(o => o.User)
                .Include(o => o.RestaurantParts)
                    .ThenInclude(p => p.Restaurant)
                        .ThenInclude(r => r.Addresses)
                .Include(o => o.RestaurantParts)
                    .ThenInclude(p => p.RestaurantAddress)
                .Include(o => o.RestaurantParts)
                    .ThenInclude(p => p.Items);
        }
    }
}
