using FuturoJobs.Api.Data;
using FuturoJobs.Api.DTOs;
using FuturoJobs.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FuturoJobs.Api.Services
{
    public class VagaService
    {
        private readonly AppDbContext _context;

        public VagaService(AppDbContext context)
        {
            _context = context;
        }

        // =============================
        // CRIAR VAGA
        // =============================
        public async Task<VagaDTO?> CreateAsync(CreateVagaDTO dto)
        {
            var empresa = await _context.Empresas.FindAsync(dto.EmpresaId);
            if (empresa == null)
                return null;

            var vaga = new Vaga
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                Modelo = dto.Modelo,
                Nivel = dto.Nivel,
                FaixaSalarial = dto.FaixaSalarial,
                EmpresaId = dto.EmpresaId,
                DataPublicacao = DateTime.UtcNow,
                Status = "Aberta"
            };

            _context.Vagas.Add(vaga);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(vaga.Id);
        }

        // =============================
        // BUSCAR POR ID
        // =============================
        public async Task<VagaDTO?> GetByIdAsync(int id)
        {
            var vaga = await _context.Vagas
                .Include(v => v.Empresa)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vaga == null)
                return null;

            return ToVagaDTO(vaga);
        }

        // =============================
        // PAGINAR VAGAS (com filtros)
        // =============================
        public async Task<(List<VagaDTO> items, int totalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? modelo = null,
            string? status = null,
            int? empresaId = null)
        {
            var query = _context.Vagas
                .Include(v => v.Empresa)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(modelo))
                query = query.Where(v => v.Modelo == modelo);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(v => v.Status == status);

            if (empresaId.HasValue)
                query = query.Where(v => v.EmpresaId == empresaId.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(v => v.DataPublicacao)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(v => ToVagaDTO(v))
                .ToListAsync();

            return (items, totalCount);
        }

        // =============================
        // ATUALIZAR VAGA
        // =============================
        public async Task<VagaDTO?> UpdateAsync(UpdateVagaDTO dto)
        {
            var vaga = await _context.Vagas.FindAsync(dto.Id);

            if (vaga == null)
                return null;

            vaga.Titulo = dto.Titulo;
            vaga.Descricao = dto.Descricao;
            vaga.Modelo = dto.Modelo;
            vaga.Nivel = dto.Nivel;
            vaga.FaixaSalarial = dto.FaixaSalarial;
            vaga.Status = dto.Status;
            vaga.EmpresaId = dto.EmpresaId;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(vaga.Id);
        }

        // =============================
        // REMOVER VAGA
        // =============================
        public async Task<bool> DeleteAsync(int id)
        {
            var vaga = await _context.Vagas.FindAsync(id);

            if (vaga == null)
                return false;

            _context.Vagas.Remove(vaga);
            await _context.SaveChangesAsync();

            return true;
        }

        // =============================
        // CONVERSOR DTO
        // =============================
        private static VagaDTO ToVagaDTO(Vaga v)
        {
            return new VagaDTO
            {
                Id = v.Id,
                Titulo = v.Titulo,
                Descricao = v.Descricao,
                Modelo = v.Modelo,
                Nivel = v.Nivel,
                FaixaSalarial = v.FaixaSalarial,
                DataPublicacao = v.DataPublicacao,
                Status = v.Status,
                EmpresaId = v.EmpresaId,
                EmpresaNome = v.Empresa?.Nome ?? string.Empty
            };
        }
    }
}
