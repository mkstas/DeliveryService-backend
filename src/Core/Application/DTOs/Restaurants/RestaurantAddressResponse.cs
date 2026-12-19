namespace Application.DTOs.Restaurants
{
    /// <summary>
    /// Represents a restaurant address.
    /// </summary>
    public record RestaurantAddressResponse(
        Guid Id,
        string Address,
        double Latitude,
        double Longitude);
}
