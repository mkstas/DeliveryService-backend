namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents an order.
    /// </summary>
    public record OrderResponse(
        Guid Id,
        Guid UserId,
        string Status,
        string Address,
        double? DeliveryLatitude,
        double? DeliveryLongitude,
        decimal Cost,
        IReadOnlyList<OrderDish>? Details,
        string? Comment,
        string? CardNumber,
        DateTime CreatedAt,
        int? EstimatedDeliveryMinutes,
        decimal? TotalDistanceKm,
        IReadOnlyList<OrderRouteStopResponse>? Route,
        IReadOnlyList<OrderPartResponse> Parts);
}
