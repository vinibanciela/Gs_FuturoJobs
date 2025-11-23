using System.Net;
using System.Net.Http.Json;
using FuturoJobs.Api.DTOs;

namespace FuturoJobs.Api.Tests
{
    public class VagasTests : IClassFixture<IntegrationTestFactory>
    {
        private readonly HttpClient _client;

        public VagasTests(IntegrationTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        // Helper para criar empresa (pré-requisito para criar vaga)
        private async Task<int> CriarEmpresaBaseAsync()
        {
            var novaEmpresa = new CreateEmpresaDTO
            {
                Nome = "Empresa Base Vagas",
                Website = "https://empresabase.com",
                Setor = "Tecnologia",
                Pais = "Brasil",
                Cidade = "São Paulo",
                Descricao = "Empresa usada para testes de vagas."
            };

            var response = await _client.PostAsJsonAsync("/api/v1/empresas", novaEmpresa);
            response.EnsureSuccessStatusCode();

            var empresa = await response.Content.ReadFromJsonAsync<EmpresaDTO>();
            Assert.NotNull(empresa);
            return empresa!.Id;
        }

        [Fact]
        public async Task Post_DeveCriarVaga_ComSucesso()
        {
            var empresaId = await CriarEmpresaBaseAsync();

            var novaVaga = new CreateVagaDTO
            {
                Titulo = "Desenvolvedor .NET Júnior",
                Descricao = "Atuar em APIs REST com .NET 8.",
                Modelo = "Remoto",
                Nivel = "Júnior",
                FaixaSalarial = "R$ 4.000 - R$ 6.000",
                // DataPublicacao e Status são definidos pela API, não enviamos aqui!
                EmpresaId = empresaId
            };

            var response = await _client.PostAsJsonAsync("/api/v1/vagas", novaVaga);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var vagaCriada = await response.Content.ReadFromJsonAsync<VagaDTO>();
            Assert.NotNull(vagaCriada);
            Assert.True(vagaCriada!.Id > 0);
            Assert.Equal("Desenvolvedor .NET Júnior", vagaCriada.Titulo);
            Assert.Equal(empresaId, vagaCriada.EmpresaId);
            Assert.Equal("Aberta", vagaCriada.Status); // Verifica se o padrão foi aplicado
        }

        [Fact]
        public async Task Get_DeveRetornarListaPaginada()
        {
            // Arrange
            var empresaId = await CriarEmpresaBaseAsync();

            var novaVaga = new CreateVagaDTO
            {
                Titulo = "Cientista de Dados Pleno",
                Descricao = "Trabalho com modelos de ML.",
                Modelo = "Híbrido",
                Nivel = "Pleno",
                FaixaSalarial = "R$ 8.000 - R$ 12.000",
                EmpresaId = empresaId
            };

            await _client.PostAsJsonAsync("/api/v1/vagas", novaVaga);

            var response = await _client.GetAsync("/api/v1/vagas?page=1&pageSize=5");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Delete_Inexistente_DeveRetornar404()
        {
            var response = await _client.DeleteAsync("/api/v1/vagas/99999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}