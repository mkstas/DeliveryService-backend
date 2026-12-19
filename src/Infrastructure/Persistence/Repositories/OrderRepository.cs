using Domain.Abstractions.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    internal class OrderRepository(PersistenceDbContext context) : IOrderRepository
    {
        public async Task CreateOrderAsync(Order order)
        {
            context.Orders.Add(order);
            await context.SaveChangesAsync();
        }

        public async Task<List<Order>> GetOrdersAsync()
        {
            return await context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersWithDetailsAsync()
        {
            return await OrdersWithDetails()
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByUserAsync(Guid userId)
        {
            return await OrdersWithDetails()
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByRestaurantAsync(Guid restaurantId)
        {
            return await OrdersWithDetails()
                .Where(o => o.RestaurantParts.Any(p => p.RestaurantId == restaurantId))
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
        {
            return await context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<Order?> GetOrderByIdWithDetailsAsync(Guid orderId)
        {
            return await OrdersWithDetails()
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task UpdateOrderAsync(Order order)
        {
            await context.SaveChangesAsync();
        }

        public async Task RemoveOrderAsync(Order order)
        {
            context.Orders.Remove(order);
            await context.SaveChangesAsync();
        }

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
