namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents order item response.
    /// </summary>
    public record OrderItemResponse(
        Guid DishId,
        string DishName,
        decimal UnitPrice,
        int Quantity);
}
