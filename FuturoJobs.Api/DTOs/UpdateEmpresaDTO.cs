namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Dados para atualizar uma empresa existente.
    /// </summary>
    public class UpdateEmpresaDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Website { get; set; }

        public string? Setor { get; set; }

        public string? Pais { get; set; }

        public string? Cidade { get; set; }

        public string? Descricao { get; set; }
    }
}
