namespace FuturoJobs.Api.Models
{
    public class Vaga
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty; // Remoto, Híbrido, Presencial

        public string? Nivel { get; set; } // Junior, Pleno, Senior

        public string? FaixaSalarial { get; set; }

        public DateTime DataPublicacao { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Aberta"; // Aberta / Fechada

        // Chave estrangeira
        public int EmpresaId { get; set; }

        // Navegação
        public Empresa? Empresa { get; set; }
    }
}
