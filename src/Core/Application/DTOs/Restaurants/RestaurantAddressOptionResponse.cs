namespace Application.DTOs.Restaurants
{
    public record RestaurantAddressOptionResponse(
        Guid Id,
        string Address,
        double Latitude,
        double Longitude,
        double? DistanceKmToClient,
        bool IsRecommended);
}
