namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Dados necessários para criar uma vaga.
    /// </summary>
    public class CreateVagaDTO
    {
        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty; // Remoto, Híbrido, Presencial

        public string? Nivel { get; set; }

        public string? FaixaSalarial { get; set; }

        public int EmpresaId { get; set; }
    }
}
