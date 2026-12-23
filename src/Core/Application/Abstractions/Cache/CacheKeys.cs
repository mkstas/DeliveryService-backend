namespace Application.Abstractions.Cache
{
    /// <summary>
    /// Provides the cache keys.
    /// </summary>
    internal class CacheKeys
    {
        /// <summary>
        /// Cache keys for permissions.
        /// </summary>
        internal static class Permission
        {
            /// <summary>
            /// Cache key for all permissions.
            /// </summary>
            public const string All = "permissions:all";
        }

        /// <summary>
        /// Cache keys for roles.
        /// </summary>
        internal static class Roles
        {
            /// <summary>
            /// Cache key for all roles.
            /// </summary>
            public const string All = "roles:all";
        }

        /// <summary>
        /// Cache keys for users.
        /// </summary>
        internal static class Users
        {
            /// <summary>
            /// Cache key for all users.
            /// </summary>
            public const string All = "users:all";

            /// <summary>
            /// Builds a cache key for a pending user registration.
            /// </summary>
            /// <param name="emailAddress">The email address.</param>
            /// <returns>The cache key.</returns>
            public static string Pending(string emailAddress)
                => $"users:pending:{emailAddress}";

            /// <summary>
            /// Builds a cache key for a user verification code.
            /// </summary>
            /// <param name="emailAddress">The email address.</param>
            /// <returns>The cache key.</returns>
            public static string VerificationCode(string emailAddress)
                => $"users:verification-code:{emailAddress}";

            /// <summary>
            /// Builds a cache key for a pending email change.
            /// </summary>
            /// <param name="userId">The user identifier.</param>
            /// <returns>The cache key.</returns>
            public static string EmailChangePending(Guid userId)
                => $"users:email-change-pending:{userId}";

            /// <summary>
            /// Builds a cache key for an email change confirmation code.
            /// </summary>
            /// <param name="userId">The user identifier.</param>
            /// <returns>The cache key.</returns>
            public static string EmailChangeCode(Guid userId)
                => $"users:email-change-code:{userId}";

            /// <summary>
            /// Builds a cache key for a pending password change.
            /// </summary>
            /// <param name="userId">The user identifier.</param>
            /// <returns>The cache key.</returns>
            public static string PasswordChangePending(Guid userId)
                => $"users:password-change-pending:{userId}";

            /// <summary>
            /// Builds a cache key for a password change confirmation code.
            /// </summary>
            /// <param name="userId">The user identifier.</param>
            /// <returns>The cache key.</returns>
            public static string PasswordChangeCode(Guid userId)
                => $"users:password-change-code:{userId}";
        }

        /// <summary>
        /// Cache keys for restaurants.
        /// </summary>
        internal static class Restaurants
        {
            /// <summary>
            /// Cache key for all restaurants.
            /// </summary>
            public const string All = "restaurants:all";
        }

        /// <summary>
        /// Cache keys for categories.
        /// </summary>
        internal static class Categories
        {
            /// <summary>
            /// Cache key for all categories.
            /// </summary>
            public const string All = "categories:all";
        }

        /// <summary>
        /// Cache keys for ingredients.
        /// </summary>
        internal static class Ingredients
        {
            /// <summary>
            /// Cache key for all ingredients.
            /// </summary>
            public const string All = "ingredients:all";
        }

        /// <summary>
        /// Cache keys for specifications.
        /// </summary>
        internal static class Specifications
        {
            /// <summary>
            /// Cache key for all specifications.
            /// </summary>
            public const string All = "specifications:all";
        }

        /// <summary>
        /// Cache keys for dishes.
        /// </summary>
        internal static class Dishes
        {
            /// <summary>
            /// Cache key for all dishes.
            /// </summary>
            public const string All = "dishes:all";
        }

        /// <summary>
        /// Cache keys for dish specifications.
        /// </summary>
        internal static class DishSpecifications
        {
            /// <summary>
            /// Cache key for all dish specifications.
            /// </summary>
            public const string All = "dish-specifications:all";
        }

        /// <summary>
        /// Cache keys for cart items.
        /// </summary>
        internal static class CartItems
        {
            /// <summary>
            /// Builds a cache key for a user's cart items.
            /// </summary>
            /// <param name="userId">The user identifier.</param>
            /// <returns>The cache key.</returns>
            public static string ByUser(Guid userId) => $"cart-items:user:{userId}";
        }

        /// <summary>
        /// Cache keys for orders.
        /// </summary>
        internal static class Orders
        {
            /// <summary>
            /// Cache key for all orders.
            /// </summary>
            public const string All = "orders:all";
        }
    }
}
