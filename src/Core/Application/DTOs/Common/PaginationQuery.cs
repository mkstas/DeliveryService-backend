using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Common
{
    /// <summary>
    /// Represents pagination query.
    /// </summary>
    public sealed class PaginationQuery
    {
        /// <summary>
        /// Gets the page.
        /// </summary>
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        /// <summary>
        /// Gets the page size.
        /// </summary>
        [Range(1, 1000)]
        public int PageSize { get; set; } = 20;
    }
}
