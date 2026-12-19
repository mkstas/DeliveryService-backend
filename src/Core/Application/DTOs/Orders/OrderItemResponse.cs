namespace Application.DTOs.Orders
{
    public record OrderItemResponse(
        Guid DishId,
        string DishName,
        decimal UnitPrice,
        int Quantity);
}
