using FuturoJobs.Api.Data;
using FuturoJobs.Api.DTOs;
using FuturoJobs.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FuturoJobs.Api.Services
{
    public class EmpresaService
    {
        private readonly AppDbContext _context;

        public EmpresaService(AppDbContext context)
        {
            _context = context;
        }

        // =============================
        // CRIAR EMPRESA
        // =============================
        public async Task<EmpresaDTO> CreateAsync(CreateEmpresaDTO dto)
        {
            var empresa = new Empresa
            {
                Nome = dto.Nome,
                Website = dto.Website,
                Setor = dto.Setor,
                Pais = dto.Pais,
                Cidade = dto.Cidade,
                Descricao = dto.Descricao
            };

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();

            return ToEmpresaDTO(empresa);
        }

        // =============================
        // BUSCAR POR ID (DETALHES)
        // =============================
        public async Task<EmpresaDetailDTO?> GetByIdAsync(int id)
        {
            var empresa = await _context.Empresas
                .Include(e => e.Vagas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (empresa == null)
                return null;

            return new EmpresaDetailDTO
            {
                Id = empresa.Id,
                Nome = empresa.Nome,
                Website = empresa.Website,
                Setor = empresa.Setor,
                Pais = empresa.Pais,
                Cidade = empresa.Cidade,
                Descricao = empresa.Descricao,
                Vagas = empresa.Vagas.Select(v => new VagaResumoDTO
                {
                    Id = v.Id,
                    Titulo = v.Titulo,
                    Modelo = v.Modelo,
                    Status = v.Status,
                    DataPublicacao = v.DataPublicacao
                }).ToList()
            };
        }

        // =============================
        // PAGINAR EMPRESAS
        // =============================
        public async Task<(List<EmpresaDTO> items, int totalCount)> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Empresas.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(e => e.Nome)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(e => ToEmpresaDTO(e))
                .ToListAsync();

            return (items, totalCount);
        }

        // =============================
        // ATUALIZAR EMPRESA
        // =============================
        public async Task<EmpresaDTO?> UpdateAsync(UpdateEmpresaDTO dto)
        {
            var empresa = await _context.Empresas.FindAsync(dto.Id);

            if (empresa == null)
                return null;

            empresa.Nome = dto.Nome;
            empresa.Website = dto.Website;
            empresa.Setor = dto.Setor;
            empresa.Pais = dto.Pais;
            empresa.Cidade = dto.Cidade;
            empresa.Descricao = dto.Descricao;

            await _context.SaveChangesAsync();

            return ToEmpresaDTO(empresa);
        }

        // =============================
        // REMOVER EMPRESA
        // =============================
        public async Task<bool> DeleteAsync(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);

            if (empresa == null)
                return false;

            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();

            return true;
        }

        // =============================
        // CONVERSOR DTO
        // =============================
        private static EmpresaDTO ToEmpresaDTO(Empresa e)
        {
            return new EmpresaDTO
            {
                Id = e.Id,
                Nome = e.Nome,
                Website = e.Website,
                Setor = e.Setor,
                Pais = e.Pais,
                Cidade = e.Cidade
            };
        }
    }
}
