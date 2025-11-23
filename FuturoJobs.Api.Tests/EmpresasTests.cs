using System.Net;
using System.Net.Http.Json;
using FuturoJobs.Api.DTOs;

namespace FuturoJobs.Api.Tests;

public class EmpresasTests : IClassFixture<IntegrationTestFactory>
{
    private readonly HttpClient _client;

    public EmpresasTests(IntegrationTestFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_DeveCriarEmpresa_ComSucesso()
    {
        var novaEmpresa = new CreateEmpresaDTO
        {
            Nome = "InovaTech Tests",
            Website = "www.teste.com",
            Setor = "TI",
            Pais = "Brasil",
            Cidade = "São Paulo",
            Descricao = "Empresa de Teste"
        };

        var response = await _client.PostAsJsonAsync("/api/v1/empresas", novaEmpresa);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var empresaCriada = await response.Content.ReadFromJsonAsync<EmpresaDTO>();
        Assert.NotNull(empresaCriada);
        Assert.True(empresaCriada.Id > 0);
    }

    [Fact]
    public async Task Get_DeveRetornarListaPaginada()
    {
        var response = await _client.GetAsync("/api/v1/empresas?page=1&pageSize=5");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Delete_Inexistente_DeveRetornar404()
    {
        var response = await _client.DeleteAsync("/api/v1/empresas/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}
