using System.Text.Json;
using Application.Abstractions.Cache;
using Application.Abstractions.Services;
using Application.Common;
using Application.DTOs.Orders;
using Application.DTOs.Restaurants;
using Domain.Abstractions.Repositories;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services
{
    /// <summary>
    /// Provides order operations.
    /// </summary>
    internal class OrderService(
        IOrderRepository orderRepository,
        IUserRepository userRepository,
        IRestaurantRepository restaurantRepository,
        IDishRepository dishRepository,
        ICacheService cacheService) : IOrderService
    {
        /// <summary>
        /// Creates order async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task CreateOrderAsync(Guid userId, CreateOrderRequest request)
        {
            _ = await userRepository.GetUserByIdAsync(userId)
                ?? throw new NotFoundException<User>(userId);

            if (request.Details is null || request.Details.Count == 0)
                throw new ArgumentException("Order details are required.", nameof(request));

            var dishIds = request.Details.Select(d => d.DishId).Distinct().ToList();
            var dishes = new List<Dish>();
            foreach (var dishId in dishIds)
            {
                var dish = await dishRepository.GetDishByIdAsync(dishId)
                    ?? throw new NotFoundException<Dish>(dishId);
                dishes.Add(dish);
            }

            var dishesById = dishes.ToDictionary(d => d.Id);
            var partsByRestaurant = request.Details
                .GroupBy(d => dishesById[d.DishId].RestaurantId)
                .ToList();

            var order = Order.Create(
                userId,
                OrderStatuses.Created,
                request.Address,
                request.DeliveryLatitude,
                request.DeliveryLongitude,
                0m,
                OrderDetailsSerializer.Serialize(request.Details),
                request.Comment,
                request.CardNumber);

            decimal totalCost = 0m;
            foreach (var restaurantGroup in partsByRestaurant)
            {
                var part = OrderRestaurantPart.Create(order.Id, restaurantGroup.Key, OrderStatuses.Created);
                foreach (var detail in restaurantGroup)
                {
                    var dish = dishesById[detail.DishId];
                    part.AddItem(OrderItem.Create(part.Id, dish.Id, dish.Name, dish.Price, detail.Quantity));
                    totalCost += dish.Price * detail.Quantity;
                }
                order.AddRestaurantPart(part);
            }

            order.ChangeCost(totalCost);

            await orderRepository.CreateOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Gets orders async.
        /// </summary>
        /// <returns>A task containing the i read only list<order response>.</returns>
        public async Task<IReadOnlyList<OrderResponse>> GetOrdersAsync()
        {
            var orders = await orderRepository.GetOrdersWithDetailsAsync();
            return [.. orders.Select(o => MapToResponse(o))];
        }

        /// <summary>
        /// Gets orders by user async.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>A task containing the i read only list<order response>.</returns>
        public async Task<IReadOnlyList<OrderResponse>> GetOrdersByUserAsync(Guid userId)
        {
            var orders = await orderRepository.GetOrdersByUserAsync(userId);
            return [.. orders.Select(o => MapToResponse(o))];
        }

        /// <summary>
        /// Gets orders by restaurant async.
        /// </summary>
        /// <param name="managerUserId">The manager user id.</param>
        /// <param name="restaurantId">The restaurant id.</param>
        /// <returns>A task containing the i read only list<order response>.</returns>
        public async Task<IReadOnlyList<OrderResponse>> GetOrdersByRestaurantAsync(Guid managerUserId, Guid restaurantId)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(managerUserId)
                ?? throw new NotFoundException<Restaurant>(managerUserId);
            if (restaurant.Id != restaurantId)
                throw new NotFoundException<Restaurant>(restaurantId);

            var orders = await orderRepository.GetOrdersByRestaurantAsync(restaurantId);
            return [.. orders.Select(o => MapToResponse(o, restaurantId))];
        }

        /// <summary>
        /// Gets order by id async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <returns>A task containing the order response.</returns>
        public async Task<OrderResponse> GetOrderByIdAsync(Guid orderId)
        {
            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);
            return MapToResponse(order);
        }

        /// <summary>
        /// Updates order async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateOrderAsync(Guid orderId, UpdateOrderRequest request)
        {
            var order = await orderRepository.GetOrderByIdAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);

            order.ChangeStatus(request.Status);
            order.ChangeAddress(request.Address);
            order.ChangeCost(request.Cost);
            order.ChangeDetails(OrderDetailsSerializer.Serialize(request.Details));
            order.ChangeComment(request.Comment);
            if (request.CardNumber is not null)
                order.ChangeCardNumber(request.CardNumber);

            await orderRepository.UpdateOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Updates order status async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusRequest request)
        {
            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);

            EnsureKnownStatus(request.Status);
            order.ChangeStatus(request.Status);
            foreach (var part in order.RestaurantParts)
                part.ChangeStatus(request.Status);

            await orderRepository.UpdateOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Updates order part status async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="partId">The part id.</param>
        /// <param name="managerUserId">The manager user id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task UpdateOrderPartStatusAsync(Guid orderId, Guid partId, Guid managerUserId, UpdateOrderPartStatusRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(managerUserId)
                ?? throw new NotFoundException<Restaurant>(managerUserId);

            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);

            var part = order.RestaurantParts.FirstOrDefault(p => p.Id == partId)
                ?? throw new NotFoundException<OrderRestaurantPart>(partId);

            if (part.RestaurantId != restaurant.Id)
                throw new NotFoundException<OrderRestaurantPart>(partId);

            EnsureKnownStatus(request.Status);
            ValidatePartTransition(part.Status, request.Status);

            if (request.Status == OrderStatuses.Delivering && part.RestaurantAddressId is null)
                throw new InvalidOperationException("Assign restaurant address before moving part to delivering.");

            part.ChangeStatus(request.Status);
            RecalculateAggregateStatus(order);

            if (order.Status == OrderStatuses.Delivering && order.RouteSummaryJson is null)
                TryCalculateRoute(order);

            await orderRepository.UpdateOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Assigns order part address async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <param name="partId">The part id.</param>
        /// <param name="managerUserId">The manager user id.</param>
        /// <param name="request">The request.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AssignOrderPartAddressAsync(Guid orderId, Guid partId, Guid managerUserId, AssignOrderPartAddressRequest request)
        {
            var restaurant = await restaurantRepository.GetUserRestaurantAsync(managerUserId)
                ?? throw new NotFoundException<Restaurant>(managerUserId);

            var order = await orderRepository.GetOrderByIdWithDetailsAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);

            var part = order.RestaurantParts.FirstOrDefault(p => p.Id == partId)
                ?? throw new NotFoundException<OrderRestaurantPart>(partId);

            if (part.RestaurantId != restaurant.Id)
                throw new NotFoundException<OrderRestaurantPart>(partId);

            var address = restaurant.Addresses.FirstOrDefault(a => a.Id == request.RestaurantAddressId)
                ?? throw new NotFoundException<RestaurantAddress>(request.RestaurantAddressId);

            part.AssignRestaurantAddress(address.Id);
            await orderRepository.UpdateOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Removes order async.
        /// </summary>
        /// <param name="orderId">The order id.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RemoveOrderAsync(Guid orderId)
        {
            var order = await orderRepository.GetOrderByIdAsync(orderId)
                ?? throw new NotFoundException<Order>(orderId);

            await orderRepository.RemoveOrderAsync(order);
            await cacheService.RemoveAsync(CacheKeys.Orders.All);
        }

        /// <summary>
        /// Ensures known status.
        /// </summary>
        /// <param name="status">The status.</param>
        private static void EnsureKnownStatus(string status)
        {
            if (!OrderStatuses.All.Contains(status))
                throw new ArgumentException($"Unknown order status '{status}'.", nameof(status));
        }

        /// <summary>
        /// Validates part transition.
        /// </summary>
        /// <param name="current">The current.</param>
        /// <param name="next">The next.</param>
        private static void ValidatePartTransition(string current, string next)
        {
            if (current == next) return;

            var allowed = current switch
            {
                OrderStatuses.Created => new[] { OrderStatuses.Cooking, OrderStatuses.Cancelled },
                OrderStatuses.Cooking => new[] { OrderStatuses.Ready, OrderStatuses.Cancelled },
                OrderStatuses.Ready => new[] { OrderStatuses.Delivering, OrderStatuses.Cancelled },
                OrderStatuses.Delivering => new[] { OrderStatuses.Completed, OrderStatuses.Cancelled },
                OrderStatuses.Completed => Array.Empty<string>(),
                OrderStatuses.Cancelled => Array.Empty<string>(),
                _ => OrderStatuses.All
            };

            if (!allowed.Contains(next))
                throw new InvalidOperationException($"Cannot change part status from '{current}' to '{next}'.");
        }

        /// <summary>
        /// Recalculates aggregate status.
        /// </summary>
        /// <param name="order">The order.</param>
        private static void RecalculateAggregateStatus(Order order)
        {
            if (order.RestaurantParts.Count == 0) return;
            var statuses = order.RestaurantParts.Select(p => p.Status).ToList();

            string aggregate;
            if (statuses.All(s => s == OrderStatuses.Cancelled)) aggregate = OrderStatuses.Cancelled;
            else if (statuses.All(s => s == OrderStatuses.Completed)) aggregate = OrderStatuses.Completed;
            else if (statuses.All(s => s == OrderStatuses.Delivering || s == OrderStatuses.Completed) && statuses.Any(s => s == OrderStatuses.Delivering))
                aggregate = OrderStatuses.Delivering;
            else if (statuses.All(s => s == OrderStatuses.Delivering)) aggregate = OrderStatuses.Delivering;
            else if (statuses.Any(s => s is OrderStatuses.Cooking or OrderStatuses.Ready or OrderStatuses.Delivering or OrderStatuses.Completed))
                aggregate = OrderStatuses.Cooking;
            else aggregate = OrderStatuses.Created;

            order.ChangeStatus(aggregate);
        }

        /// <summary>
        /// Tries to calculate route.
        /// </summary>
        /// <param name="order">The order.</param>
        private static void TryCalculateRoute(Order order)
        {
            if (order.DeliveryLatitude is null || order.DeliveryLongitude is null) return;

            var pickupStops = order.RestaurantParts
                .Where(p => p.RestaurantAddress is not null)
                .Select(p => p.RestaurantAddress!)
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .Select(a => new OrderRouteStopResponse(a.RestaurantId, a.Id, a.Address, a.Latitude, a.Longitude, "Pickup"))
                .ToList();

            if (pickupStops.Count == 0) return;

            var destination = new OrderRouteStopResponse(null, null, order.Address, order.DeliveryLatitude.Value, order.DeliveryLongitude.Value, "Delivery");
            var route = DeliveryRouteCalculator.Calculate(pickupStops, destination);
            if (route is null) return;

            order.SetRoute(OrderRouteSerializer.Serialize(route.Value.Stops), route.Value.DistanceKm, route.Value.EtaMinutes);
        }

        /// <summary>
        /// Maps to response.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="restaurantIdForContext">The restaurant id for context.</param>
        /// <returns>The order response.</returns>
        private static OrderResponse MapToResponse(Order order, Guid? restaurantIdForContext = null)
        {
            var details = OrderDetailsSerializer.Deserialize(order.Details);
            if ((details is null || details.Count == 0) && order.RestaurantParts.Count > 0)
            {
                details = [.. order.RestaurantParts
                    .SelectMany(p => p.Items)
                    .GroupBy(i => i.DishId)
                    .Select(g => new OrderDish(g.Key, g.Sum(x => x.Quantity)))];
            }

            var parts = order.RestaurantParts
                .Select(part => MapPart(order, part, restaurantIdForContext))
                .ToList();

            return new OrderResponse(
                order.Id,
                order.UserId,
                order.Status,
                order.Address,
                order.DeliveryLatitude,
                order.DeliveryLongitude,
                order.Cost,
                details,
                order.Comment,
                order.CardNumber,
                order.CreatedAt,
                order.EstimatedDeliveryMinutes,
                order.TotalDistanceKm,
                OrderRouteSerializer.Deserialize(order.RouteSummaryJson),
                parts);
        }

        /// <summary>
        /// Maps part.
        /// </summary>
        /// <param name="order">The order.</param>
        /// <param name="part">The part.</param>
        /// <param name="restaurantIdForContext">The restaurant id for context.</param>
        /// <returns>The order part response.</returns>
        private static OrderPartResponse MapPart(Order order, OrderRestaurantPart part, Guid? restaurantIdForContext)
        {
            var includeAddresses = restaurantIdForContext is null || restaurantIdForContext == part.RestaurantId;
            var addresses = new List<RestaurantAddressOptionResponse>();
            Guid? recommendedAddressId = null;

            if (includeAddresses && part.Restaurant?.Addresses is { Count: > 0 } sourceAddresses)
            {
                var options = sourceAddresses.Select(a =>
                {
                    double? distance = null;
                    if (order.DeliveryLatitude is not null && order.DeliveryLongitude is not null)
                        distance = Math.Round(DeliveryRouteCalculator.HaversineKm(order.DeliveryLatitude.Value, order.DeliveryLongitude.Value, a.Latitude, a.Longitude), 2);
                    return new { Address = a, Distance = distance };
                }).ToList();

                var minDistance = options.Where(o => o.Distance.HasValue).MinBy(o => o.Distance)?.Distance;
                recommendedAddressId = options.FirstOrDefault(o => o.Distance.HasValue && o.Distance == minDistance)?.Address.Id;

                addresses = [.. options
                    .OrderBy(o => o.Distance ?? double.MaxValue)
                    .ThenBy(o => o.Address.Address)
                    .Select(o => new RestaurantAddressOptionResponse(o.Address.Id, o.Address.Address, o.Address.Latitude, o.Address.Longitude, o.Distance, o.Address.Id == recommendedAddressId))];
            }

            return new OrderPartResponse(
                part.Id,
                part.RestaurantId,
                part.Restaurant?.Name ?? string.Empty,
                part.Status,
                part.RestaurantAddressId,
                recommendedAddressId,
                [.. part.Items.Select(i => new OrderItemResponse(i.DishId, i.DishName, i.UnitPrice, i.Quantity))],
                addresses);
        }
    }
}
