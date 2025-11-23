namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Representa um link HATEOAS.
    /// </summary>
    public record LinkDTO(string Href, string Rel, string Method);
}
