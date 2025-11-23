namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Dados necessários para criar uma empresa.
    /// </summary>
    public class CreateEmpresaDTO
    {
        public string Nome { get; set; } = string.Empty;

        public string? Website { get; set; }

        public string? Setor { get; set; }

        public string? Pais { get; set; }

        public string? Cidade { get; set; }

        public string? Descricao { get; set; }
    }
}
