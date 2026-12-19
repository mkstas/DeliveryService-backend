using Application.DTOs.Orders;

namespace Application.Abstractions.Services
{
    /// <summary>
    /// Provides operations for managing orders.
    /// </summary>
    public interface IOrderService
    {
        Task CreateOrderAsync(Guid userId, CreateOrderRequest request);
        Task<IReadOnlyList<OrderResponse>> GetOrdersAsync();
        Task<IReadOnlyList<OrderResponse>> GetOrdersByUserAsync(Guid userId);
        Task<IReadOnlyList<OrderResponse>> GetOrdersByRestaurantAsync(Guid managerUserId, Guid restaurantId);
        Task<OrderResponse> GetOrderByIdAsync(Guid orderId);
        Task UpdateOrderAsync(Guid orderId, UpdateOrderRequest request);
        Task UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request);
        Task UpdateOrderPartStatusAsync(Guid orderId, Guid partId, Guid managerUserId, UpdateOrderPartStatusRequest request);
        Task AssignOrderPartAddressAsync(Guid orderId, Guid partId, Guid managerUserId, AssignOrderPartAddressRequest request);
        Task RemoveOrderAsync(Guid orderId);
    }
}
