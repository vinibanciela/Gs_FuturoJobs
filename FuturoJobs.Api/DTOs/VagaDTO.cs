namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Representa uma vaga de profissão do futuro.
    /// </summary>
    public class VagaDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty; // Remoto, Híbrido, Presencial

        public string? Nivel { get; set; } // Júnior, Pleno, Sênior etc.

        public string? FaixaSalarial { get; set; }

        public DateTime DataPublicacao { get; set; }

        public string Status { get; set; } = "Aberta";

        public int EmpresaId { get; set; }

        public string EmpresaNome { get; set; } = string.Empty;
    }
}
