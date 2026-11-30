using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Oficina.IntegrationTests.Infra;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class AutenticacaoTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Login_com_credencial_valida_retorna_token()
    {
        var resposta = await Login(api.CreateClient(), api.AdminEmail.ToUpperInvariant(), api.AdminSenha);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(corpo.GetProperty("token").GetString()!);
        Assert.True(corpo.GetProperty("expiraEm").GetDateTimeOffset() > DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Login_com_senha_errada_e_email_inexistente_retornam_o_mesmo_401()
    {
        var http = api.CreateClient();
        var senhaErrada = await Login(http, api.AdminEmail, "senha-errada-123");
        var emailInexistente = await Login(http, "ninguem@oficina.test", api.AdminSenha);

        Assert.Equal(HttpStatusCode.Unauthorized, senhaErrada.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, emailInexistente.StatusCode);
        Assert.Equal(await SemTraceId(senhaErrada), await SemTraceId(emailInexistente));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"email\":null,\"senha\":null}")]
    [InlineData("isto não é json")]
    [InlineData("{\"email\":\"a\\u0000@b.com\",\"senha\":\"qualquer-senha\"}")]
    public async Task Login_sem_dados_validos_nunca_retorna_500(string json)
    {
        var resposta = await api.CreateClient()
            .PostAsync("/api/auth/login", new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Contains(resposta.StatusCode, new[] { HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized });
    }

    [Fact]
    public async Task Rota_protegida_sem_token_retorna_401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateClient().GetAsync("/api/sonda")).StatusCode);

    [Fact]
    public async Task Rota_protegida_com_token_valido_retorna_200()
    {
        var http = await api.CriarClienteAdminAsync();
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync("/api/sonda")).StatusCode);
    }

    [Fact]
    public async Task Token_assinado_com_outra_chave_retorna_401()
    {
        var chave = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(48));
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            "oficina-testes", "oficina-testes", expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)));
        var http = api.CreateClient();
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        Assert.Equal(HttpStatusCode.Unauthorized, (await http.GetAsync("/api/sonda")).StatusCode);
    }

    [Fact]
    public async Task Swagger_json_responde_200_e_declara_o_esquema_Bearer()
    {
        var resposta = await api.CreateClient().GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var doc = await resposta.Content.ReadFromJsonAsync<JsonElement>();
        var esquema = doc.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("bearer", esquema.GetProperty("scheme").GetString());
    }

    [Fact]
    public async Task Swagger_documenta_cada_operacao_e_so_exige_token_das_administrativas()
    {
        var doc = await api.CreateClient().GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var operacoes = doc.GetProperty("paths").EnumerateObject()
            .Where(rota => rota.Name != "/api/sonda")
            .SelectMany(rota => rota.Value.EnumerateObject()
                .Select(op => (Rota: rota.Name, Metodo: op.Name, Corpo: op.Value)))
            .ToList();

        Assert.All(operacoes, o => Assert.True(
            o.Corpo.TryGetProperty("summary", out var resumo) && resumo.GetString()!.Length > 0,
            $"sem resumo: {o.Metodo} {o.Rota}"));
        Assert.All(operacoes, o =>
        {
            var anonima = o.Rota.StartsWith("/api/acompanhamento") || o.Rota == "/api/auth/login";
            var exigeToken = o.Corpo.TryGetProperty("security", out var seguranca)
                && seguranca.EnumerateArray().Any(r => r.TryGetProperty("Bearer", out _));
            Assert.True(exigeToken != anonima, $"segurança incorreta: {o.Metodo} {o.Rota}");
        });
    }

    [Theory]
    [InlineData("AbrirOsRequest", "documentoCliente")]
    [InlineData("VeiculoOsDto", "placa")]
    [InlineData("ClienteRequest", "documento")]
    [InlineData("ItemEstoqueRequest", "codigo")]
    public async Task Swagger_traz_exemplos_nos_corpos_principais(string esquema, string propriedade)
    {
        var doc = await api.CreateClient().GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");

        var definicao = doc.GetProperty("components").GetProperty("schemas").GetProperty(esquema)
            .GetProperty("properties").GetProperty(propriedade);

        Assert.True(definicao.TryGetProperty("example", out _), $"sem exemplo: {esquema}.{propriedade}");
    }

    [Theory]
    [InlineData("/api/clientes", true)]
    [InlineData("/api/acompanhamento/00000000000000000000000000000000", false)]
    [InlineData("/health", false)]
    public async Task Respostas_trazem_cabecalhos_de_seguranca(string rota, bool autenticar)
    {
        var http = autenticar ? await api.CriarClienteAdminAsync() : api.CreateClient();

        var resposta = await http.GetAsync(rota);

        Assert.Equal("nosniff", resposta.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("same-origin", resposta.Headers.GetValues("Cross-Origin-Resource-Policy").Single());
        if (rota.StartsWith("/api/"))
            Assert.True(resposta.Headers.CacheControl?.NoStore, "dados da API não devem ficar em cache");
    }

    [Fact]
    public async Task Health_e_anonimo() =>
        Assert.Equal(HttpStatusCode.OK, (await api.CreateClient().GetAsync("/health")).StatusCode);

    [Theory]
    [InlineData("Jwt:Chave", "curta")]
    [InlineData("Jwt:Chave", "")]
    [InlineData("Admin:Senha", "curta")]
    public void Aplicacao_nao_inicia_com_segredo_ausente_ou_curto(string chave, string valor)
    {
        using var semSegredo = api.WithWebHostBuilder(b => b.UseSetting(chave, valor));
        var erro = Assert.ThrowsAny<Exception>(() => semSegredo.CreateClient());
        Assert.Contains(chave.Replace(":", "__"), erro.ToString());
    }

    [Fact]
    public async Task Excesso_de_tentativas_de_login_retorna_429()
    {
        using var limitada = api.WithWebHostBuilder(b => b.UseSetting("RateLimit:PorMinuto", "3"));
        var http = limitada.CreateClient();
        var status = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
            status.Add((await Login(http, api.AdminEmail, "senha-errada-123")).StatusCode);

        Assert.All(status.Take(3), s => Assert.Equal(HttpStatusCode.Unauthorized, s));
        Assert.Equal(HttpStatusCode.TooManyRequests, status[^1]);
    }

    private static Task<HttpResponseMessage> Login(HttpClient http, string email, string senha) =>
        http.PostAsJsonAsync("/api/auth/login", new { email, senha });

    private static async Task<string> SemTraceId(HttpResponseMessage resposta)
    {
        var json = JsonNode.Parse(await resposta.Content.ReadAsStringAsync())!.AsObject();
        json.Remove("traceId");
        return json.ToJsonString();
    }
}
