using System.Text.Json;
using Application.DTOs.Orders;

namespace Application.Common
{
    internal static class OrderRouteSerializer
    {
        private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

        public static string? Serialize(IReadOnlyList<OrderRouteStopResponse>? stops)
            => stops is null ? null : JsonSerializer.Serialize(stops, Options);

        public static IReadOnlyList<OrderRouteStopResponse>? Deserialize(string? json)
            => string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize<List<OrderRouteStopResponse>>(json, Options);
    }
}
