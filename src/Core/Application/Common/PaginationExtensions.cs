using Application.DTOs.Common;

namespace Application.Common
{
    /// <summary>
    /// Provides extension methods for pagination.
    /// </summary>
    public static class PaginationExtensions
    {
        /// <summary>
        /// Converts to paged.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="pagination">The pagination.</param>
        /// <returns>The paged response t.</returns>
        public static PagedResponse<T> ToPaged<T>(this IReadOnlyList<T> source, PaginationQuery pagination)
        {
            var page = Math.Max(pagination.Page, 1);
            var pageSize = Math.Clamp(pagination.PageSize, 1, 1000);
            var skip = (long)(page - 1) * pageSize;

            var items = skip > int.MaxValue
                ? []
                : source.Skip((int)skip).Take(pageSize).ToList();

            return new PagedResponse<T>(items, page, pageSize, source.Count);
        }
    }
}
