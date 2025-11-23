namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Representa uma empresa de forma resumida.
    /// </summary>
    public class EmpresaDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Website { get; set; }

        public string? Setor { get; set; }

        public string? Pais { get; set; }

        public string? Cidade { get; set; }
    }
}
