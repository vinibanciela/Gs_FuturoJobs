namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Detalhes de uma empresa, incluindo suas vagas.
    /// </summary>
    public class EmpresaDetailDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Website { get; set; }

        public string? Setor { get; set; }

        public string? Pais { get; set; }

        public string? Cidade { get; set; }

        public string? Descricao { get; set; }

        /// <summary>
        /// Vagas publicadas pela empresa (resumo).
        /// </summary>
        public List<VagaResumoDTO> Vagas { get; set; } = new();
    }
}
