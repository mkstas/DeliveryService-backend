namespace Application.DTOs.Orders
{
    public record OrderRouteStopResponse(
        Guid? RestaurantId,
        Guid? RestaurantAddressId,
        string Address,
        double Latitude,
        double Longitude,
        string Kind);
}
