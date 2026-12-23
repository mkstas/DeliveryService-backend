namespace Application.Common
{
    /// <summary>
    /// Provides order status constants and allowed values.
    /// </summary>
    public static class OrderStatuses
    {
        /// <summary>
        /// Status for a newly created order.
        /// </summary>
        public const string Created = "Created";

        /// <summary>
        /// Status for an order being prepared.
        /// </summary>
        public const string Cooking = "Cooking";

        /// <summary>
        /// Status for an order ready for delivery.
        /// </summary>
        public const string Ready = "Ready";

        /// <summary>
        /// Status for an order in delivery.
        /// </summary>
        public const string Delivering = "Delivering";

        /// <summary>
        /// Status for a completed order.
        /// </summary>
        public const string Completed = "Completed";

        /// <summary>
        /// Status for a cancelled order.
        /// </summary>
        public const string Cancelled = "Cancelled";

        /// <summary>
        /// Gets all supported order statuses.
        /// </summary>
        public static readonly string[] All = [Created, Cooking, Ready, Delivering, Completed, Cancelled];
    }
}
