namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Dados para atualizar uma vaga existente.
    /// </summary>
    public class UpdateVagaDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;

        public string? Nivel { get; set; }

        public string? FaixaSalarial { get; set; }

        public string Status { get; set; } = "Aberta";

        public int EmpresaId { get; set; }
    }
}
