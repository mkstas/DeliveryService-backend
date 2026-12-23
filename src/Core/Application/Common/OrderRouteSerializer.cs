using System.Text.Json;
using Application.DTOs.Orders;

namespace Application.Common
{
    /// <summary>
    /// Represents order route serializer.
    /// </summary>
    internal static class OrderRouteSerializer
    {
        private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

        /// <summary>
        /// Serializes.
        /// </summary>
        /// <param name="stops">The stops.</param>
        /// <returns>The string.</returns>
        public static string? Serialize(IReadOnlyList<OrderRouteStopResponse>? stops)
            => stops is null ? null : JsonSerializer.Serialize(stops, Options);

        /// <summary>
        /// Deserializes.
        /// </summary>
        /// <param name="json">The json.</param>
        /// <returns>The i read only list order route stop response.</returns>
        public static IReadOnlyList<OrderRouteStopResponse>? Deserialize(string? json)
            => string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize<List<OrderRouteStopResponse>>(json, Options);
    }
}
