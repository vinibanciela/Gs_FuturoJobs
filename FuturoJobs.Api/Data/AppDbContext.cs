using FuturoJobs.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FuturoJobs.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Empresa> Empresas { get; set; } = null!;
        public DbSet<Vaga> Vagas { get; set; }  = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tabela Empresas
            modelBuilder.Entity<Empresa>()
                .ToTable("Empresas")
                .HasKey(e => e.Id);

            modelBuilder.Entity<Empresa>()
                .Property(e => e.Nome)
                .IsRequired()
                .HasMaxLength(150);

            // Tabela Vagas
            modelBuilder.Entity<Vaga>()
                .ToTable("Vagas")
                .HasKey(v => v.Id);

            modelBuilder.Entity<Vaga>()
                .Property(v => v.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Vaga>()
                .Property(v => v.Modelo)
                .IsRequired()
                .HasMaxLength(20);

            // Relacionamento Empresa (1) -> Vagas (N)
            modelBuilder.Entity<Empresa>()
                .HasMany(e => e.Vagas)
                .WithOne(v => v.Empresa)
                .HasForeignKey(v => v.EmpresaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
