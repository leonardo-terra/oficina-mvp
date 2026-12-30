using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Oficina.Api;
using Oficina.Api.Erros;
using Oficina.Application.Atendimento;
using Oficina.Application.Auth;
using Oficina.Application.Cadastro;
using Oficina.Application.Catalogo;
using Oficina.Application.Estoque;
using Oficina.Infrastructure;
using Oficina.Infrastructure.Persistencia;
using Oficina.Infrastructure.Seguranca;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AdicionarInfraestrutura(config);
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<VeiculoService>();
builder.Services.AddScoped<ServicoCatalogoService>();
builder.Services.AddScoped<EstoqueService>();
builder.Services.AddScoped<OrdemServicoService>();
builder.Services.AddScoped<AcompanhamentoService>();
builder.Services.AddScoped<ConsultasOrdemServico>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<TratadorDeExcecoes>();
builder.Services.AddHealthChecks();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<OpcoesJwt>((o, jwt) =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Emissor,
            ValidAudience = jwt.Audiencia,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Chave)),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromSeconds(30),
        };
    });

// Negar por padrão: só é anônimo o que declarar AllowAnonymous.
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

var porMinuto = config.GetValue("RateLimit:PorMinuto", 60);
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(Politicas.LimitePublico, contexto => RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = porMinuto, Window = TimeSpan.FromMinutes(1) }));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Oficina API",
        Version = "v1",
        Description = "Gestão de ordens de serviço, clientes, veículos, serviços, peças e insumos.",
    });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Token obtido em POST /api/auth/login.",
    });
    o.OperationFilter<FiltroSegurancaSwagger>();
    foreach (var assembly in new[] { "Oficina.Api", "Oficina.Application" })
        o.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $"{assembly}.xml"));
});

var app = builder.Build();

if (app.Configuration.GetValue("Database:MigrateOnStartup", false))
{
    using var escopo = app.Services.CreateScope();
    await escopo.ServiceProvider.GetRequiredService<OficinaDbContext>().Database.MigrateAsync();
    await escopo.ServiceProvider.GetRequiredService<SeedAdministrador>().ExecutarAsync();
}

// OnStarting garante os cabeçalhos também nas respostas de erro.
app.Use((contexto, proximo) =>
{
    contexto.Response.OnStarting(() =>
    {
        var cabecalhos = contexto.Response.Headers;
        cabecalhos.XContentTypeOptions = "nosniff";
        cabecalhos["Cross-Origin-Resource-Policy"] = "same-origin";
        if (contexto.Request.Path.StartsWithSegments("/api"))
            cabecalhos.CacheControl = "no-store";
        return Task.CompletedTask;
    });
    return proximo(contexto);
});

app.UseExceptionHandler();

if (app.Configuration.GetValue("Swagger:Habilitado", true))
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.EnablePersistAuthorization();
        o.DisplayRequestDuration();
        o.EnableFilter();
        o.DocExpansion(DocExpansion.None);
    });
}

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();
app.Run();

public partial class Program;
