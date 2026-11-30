using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Oficina.IntegrationTests.Infra;

/// <summary>API real sobre um PostgreSQL descartável. Os segredos são aleatórios a cada execução.</summary>
public class OficinaApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _banco = new PostgreSqlBuilder("postgres:17-alpine").Build();

    public string AdminEmail { get; } = "admin@oficina.test";

    public string AdminSenha { get; } = Aleatorio(18);

    public async Task InitializeAsync() => await _banco.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _banco.DisposeAsync();
    }

    public Task<HttpClient> CriarClienteAdminAsync() => CriarClienteAdminAsync(this);

    /// <summary>Autentica no host informado; cada host tem a própria chave JWT.</summary>
    public async Task<HttpClient> CriarClienteAdminAsync(WebApplicationFactory<Program> host)
    {
        var http = host.CreateClient();
        var resposta = await http.PostAsJsonAsync("/api/auth/login", new { email = AdminEmail, senha = AdminSenha });
        resposta.EnsureSuccessStatusCode();
        var token = (await resposta.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return http;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Oficina", _banco.GetConnectionString());
        builder.UseSetting("Jwt:Chave", Aleatorio(48));
        builder.UseSetting("Jwt:Emissor", "oficina-testes");
        builder.UseSetting("Jwt:Audiencia", "oficina-testes");
        builder.UseSetting("Admin:Email", AdminEmail);
        builder.UseSetting("Admin:Senha", AdminSenha);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("RateLimit:PorMinuto", "100000");
        builder.ConfigureTestServices(servicos =>
            servicos.AddControllers().AddApplicationPart(typeof(SondaController).Assembly));
    }

    private static string Aleatorio(int bytes) => Convert.ToBase64String(RandomNumberGenerator.GetBytes(bytes));
}

[CollectionDefinition(Nome)]
public class ColecaoApi : ICollectionFixture<OficinaApiFactory>
{
    public const string Nome = "api";
}
