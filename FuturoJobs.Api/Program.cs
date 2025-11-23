using FuturoJobs.Api.Data;
using FuturoJobs.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ===================================================================
// 1) CONFIGURAÇÃO DE SERVIÇOS
// ===================================================================

// ---- AddControllers (via Controllers estilo KAOW)
builder.Services.AddControllers();

// ---- AddDbContext (conexão SQL Server ou Azure SQL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ---- AddScoped Services da Aplicação
builder.Services.AddScoped<EmpresaService>();
builder.Services.AddScoped<VagaService>();

// ---- Versionamento da API
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});

// ---- Swagger + documentação
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FuturoJobs API",
        Version = "v1",
        Description = "API para gerenciamento de Empresas e Vagas de profissões do futuro."
    });

    // Suporta XML comments (opcional, remove se não usar)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ---- CORS AllowAll para testes locais e front-end futuramente
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

// ---- HealthChecks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

// ---- Tracing Automático - Application Insights na Azure
builder.Services.AddApplicationInsightsTelemetry();

// ===================================================================
// 2) APLICAÇÃO - PIPELINE
// ===================================================================

var app = builder.Build();

// ---- Migrar banco automaticamente ao iniciar (exceto em testes)
if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Aplicando migrations do banco de dados...");
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        logger.LogInformation("Migrations aplicadas com sucesso.");
    }
    catch (Exception ex)
    {
        // Não derruba a aplicação – só loga o problema
        logger.LogError(ex,
            "WARNING: Erro ao aplicar migrations no startup. A API continuará rodando, " +
            "mas verifique a configuração do banco de dados.");
    }
}

// ---- Swagger em dev e prod
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FuturoJobs API v1");
    c.RoutePrefix = "swagger";
});

// ---- CORS
app.UseCors("AllowAll");

// ---- Roteamento
app.UseRouting();

// ---- Autorizações (não usamos auth, mas o middleware é opcional)
app.UseAuthorization();

// ---- MapControllers
app.MapControllers();

// ---- HEALTH ENDPOINTS
app.MapHealthChecks("/health/ready");   // Verifica DB
app.MapGet("/health/live", () => "API está viva!");

// ===================================================================
// 3) RODAR A APLICAÇÃO
// ===================================================================

app.Run();


// NECESSÁRIO PARA O TESTE ENXERGAR O PROGRAM:
public partial class Program { }