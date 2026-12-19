using Application.DTOs.Orders;

namespace Application.Common
{
    internal static class DeliveryRouteCalculator
    {
        private const double AverageSpeedKmh = 25d;
        private const int PickupMinutesPerStop = 7;

        public static (IReadOnlyList<OrderRouteStopResponse> Stops, decimal DistanceKm, int EtaMinutes)? Calculate(
            IReadOnlyList<OrderRouteStopResponse> pickupStops,
            OrderRouteStopResponse destination)
        {
            if (pickupStops.Count == 0) return null;

            var bestOrder = GetBestOrder(pickupStops, destination);
            var ordered = bestOrder.Select(i => pickupStops[i]).ToList();
            ordered.Add(destination);

            double totalKm = 0;
            double? currentLat = null;
            double? currentLon = null;
            foreach (var stop in ordered)
            {
                if (currentLat is not null)
                    totalKm += HaversineKm(currentLat.Value, currentLon!.Value, stop.Latitude, stop.Longitude);
                currentLat = stop.Latitude;
                currentLon = stop.Longitude;
            }

            // include first leg from first pickup to itself as zero; route starts at first pickup.
            // Better: compute minimal path from any start pickup through all pickups to destination.
            // Recompute using bestOrder as permutation with implicit start at first element.
            totalKm = 0;
            for (var i = 0; i < ordered.Count - 1; i++)
                totalKm += HaversineKm(ordered[i].Latitude, ordered[i].Longitude, ordered[i + 1].Latitude, ordered[i + 1].Longitude);

            var eta = (int)Math.Ceiling(totalKm / AverageSpeedKmh * 60d) + pickupStops.Count * PickupMinutesPerStop;
            return (ordered, Math.Round((decimal)totalKm, 2), Math.Max(eta, 1));
        }

        private static IReadOnlyList<int> GetBestOrder(IReadOnlyList<OrderRouteStopResponse> stops, OrderRouteStopResponse destination)
        {
            var indexes = Enumerable.Range(0, stops.Count).ToArray();
            if (stops.Count <= 1) return indexes;

            var best = indexes.ToArray();
            var bestDistance = double.MaxValue;

            foreach (var permutation in Permute(indexes))
            {
                var distance = 0d;
                for (var i = 0; i < permutation.Count - 1; i++)
                    distance += HaversineKm(stops[permutation[i]].Latitude, stops[permutation[i]].Longitude, stops[permutation[i + 1]].Latitude, stops[permutation[i + 1]].Longitude);
                var last = permutation[^1];
                distance += HaversineKm(stops[last].Latitude, stops[last].Longitude, destination.Latitude, destination.Longitude);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = permutation.ToArray();
                }
            }

            return best;
        }

        private static IEnumerable<IReadOnlyList<int>> Permute(int[] items)
        {
            var results = new List<IReadOnlyList<int>>();
            PermuteRecursive(items, 0, results);
            return results;
        }

        private static void PermuteRecursive(int[] items, int start, List<IReadOnlyList<int>> results)
        {
            if (start == items.Length - 1)
            {
                results.Add(items.ToArray());
                return;
            }

            for (var i = start; i < items.Length; i++)
            {
                (items[start], items[i]) = (items[i], items[start]);
                PermuteRecursive(items, start + 1, results);
                (items[start], items[i]) = (items[i], items[start]);
            }
        }

        public static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double radiusKm = 6371d;
            var dLat = DegreesToRadians(lat2 - lat1);
            var dLon = DegreesToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            return radiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180d;
    }
}
