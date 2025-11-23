namespace FuturoJobs.Api.DTOs
{
    /// <summary>
    /// Resumo de vaga para ser usado dentro de EmpresaDetailDTO.
    /// </summary>
    public class VagaResumoDTO
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty; // Remoto, Híbrido, Presencial

        public string Status { get; set; } = "Aberta";

        public DateTime DataPublicacao { get; set; }
    }
}
