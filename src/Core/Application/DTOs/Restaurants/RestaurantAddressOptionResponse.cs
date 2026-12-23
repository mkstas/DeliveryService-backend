namespace Application.DTOs.Restaurants
{
    /// <summary>
    /// Represents restaurant address option response.
    /// </summary>
    public record RestaurantAddressOptionResponse(
        Guid Id,
        string Address,
        double Latitude,
        double Longitude,
        double? DistanceKmToClient,
        bool IsRecommended);
}
