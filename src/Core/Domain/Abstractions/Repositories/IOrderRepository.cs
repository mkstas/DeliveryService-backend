using Domain.Entities;

namespace Domain.Abstractions.Repositories
{
    /// <summary>
    /// Provides read/write access to orders.
    /// </summary>
    public interface IOrderRepository
    {
        Task CreateOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(Guid orderId);
        Task<Order?> GetOrderByIdWithDetailsAsync(Guid orderId);
        Task<List<Order>> GetOrdersAsync();
        Task<List<Order>> GetOrdersWithDetailsAsync();
        Task<List<Order>> GetOrdersByUserAsync(Guid userId);
        Task<List<Order>> GetOrdersByRestaurantAsync(Guid restaurantId);
        Task UpdateOrderAsync(Order order);
        Task RemoveOrderAsync(Order order);
    }
}
