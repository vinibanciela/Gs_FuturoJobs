namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Modelo padrão de resposta de erro com links HATEOAS.
    /// </summary>
    public record ErrorResponse(string Message)
    {
        public List<LinkDTO> Links { get; set; } = new();
    }
}
