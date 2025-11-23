namespace FuturoJobs.Api.Models
{
    public class Empresa
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Website { get; set; }

        public string? Setor { get; set; }

        public string? Pais { get; set; }

        public string? Cidade { get; set; }

        public string? Descricao { get; set; }

        // Relacionamento 1:N → Uma empresa possui várias vagas
        public ICollection<Vaga> Vagas { get; set; } = new List<Vaga>();
    }
}
