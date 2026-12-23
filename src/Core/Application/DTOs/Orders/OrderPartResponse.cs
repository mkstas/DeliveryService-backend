using Application.DTOs.Restaurants;

namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents order part response.
    /// </summary>
    public record OrderPartResponse(
        Guid Id,
        Guid RestaurantId,
        string RestaurantName,
        string Status,
        Guid? AssignedRestaurantAddressId,
        Guid? RecommendedRestaurantAddressId,
        IReadOnlyList<OrderItemResponse> Items,
        IReadOnlyList<RestaurantAddressOptionResponse> AvailableAddresses);
}
