namespace Application.Common
{
    public static class OrderStatuses
    {
        public const string Created = "Created";
        public const string Cooking = "Cooking";
        public const string Ready = "Ready";
        public const string Delivering = "Delivering";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        public static readonly string[] All = [Created, Cooking, Ready, Delivering, Completed, Cancelled];
    }
}
