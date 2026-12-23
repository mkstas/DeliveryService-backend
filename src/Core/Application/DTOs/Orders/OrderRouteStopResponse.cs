namespace Application.DTOs.Orders
{
    /// <summary>
    /// Represents order route stop response.
    /// </summary>
    public record OrderRouteStopResponse(
        Guid? RestaurantId,
        Guid? RestaurantAddressId,
        string Address,
        double Latitude,
        double Longitude,
        string Kind);
}
