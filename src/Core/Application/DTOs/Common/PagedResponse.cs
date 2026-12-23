namespace Application.DTOs.Common
{
    /// <summary>
    /// Represents paged response.
    /// </summary>
    /// <typeparam name="T">The t type.</typeparam>
    public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
    {
        /// <summary>
        /// Gets the total pages.
        /// </summary>
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
