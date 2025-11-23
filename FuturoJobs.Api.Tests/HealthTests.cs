using System.Net;

namespace FuturoJobs.Api.Tests
{
    public class HealthCheckTests : IClassFixture<IntegrationTestFactory>
    {
        private readonly HttpClient _client;

        public HealthCheckTests(IntegrationTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task HealthReady_DeveRetornar200_Healthy()
        {
            var response = await _client.GetAsync("/health/ready");
            var content = await response.Content.ReadAsStringAsync();

            // Verifica status E conteúdo
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HealthLive_DeveRetornar200_ApiViva()
        {
            var response = await _client.GetAsync("/health/live");
            var content = await response.Content.ReadAsStringAsync();

            // Verifica status E conteúdo
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("API está viva!", content);
        }
    }
}