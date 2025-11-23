namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Resposta paginada com suporte a HATEOAS.
    /// </summary>
    public record PagedResponse<T>(
        IEnumerable<T> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages
    )
    {
        public List<LinkDTO> Links { get; set; } = new();
    }
}
