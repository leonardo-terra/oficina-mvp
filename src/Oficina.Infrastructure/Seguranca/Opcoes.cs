using System.Text;
using Microsoft.Extensions.Configuration;

namespace Oficina.Infrastructure.Seguranca;

public sealed record OpcoesJwt(string Chave, string Emissor, string Audiencia, int ExpiracaoMinutos)
{
    private const int BytesMinimos = 32;

    public static OpcoesJwt Ler(IConfiguration config)
    {
        var chave = config.Obrigatorio("Jwt:Chave");
        if (Encoding.UTF8.GetByteCount(chave) < BytesMinimos)
            throw new InvalidOperationException($"Jwt__Chave deve ter ao menos {BytesMinimos} bytes.");

        var expiracao = int.TryParse(config["Jwt:ExpiracaoMinutos"], out var minutos) && minutos > 0 ? minutos : 60;
        return new OpcoesJwt(
            chave,
            config["Jwt:Emissor"] is { Length: > 0 } emissor ? emissor : "oficina",
            config["Jwt:Audiencia"] is { Length: > 0 } audiencia ? audiencia : "oficina",
            expiracao);
    }
}

public sealed record OpcoesAdmin(string Email, string Senha)
{
    private const int TamanhoMinimoSenha = 12;

    public static OpcoesAdmin Ler(IConfiguration config)
    {
        var email = Domain.Cadastro.Email.Criar(config.Obrigatorio("Admin:Email")).Valor;
        var senha = config.Obrigatorio("Admin:Senha");
        return senha.Length >= TamanhoMinimoSenha
            ? new OpcoesAdmin(email, senha)
            : throw new InvalidOperationException($"Admin__Senha deve ter ao menos {TamanhoMinimoSenha} caracteres.");
    }
}

internal static class ConfiguracaoObrigatoria
{
    public static string Obrigatorio(this IConfiguration config, string chave) =>
        config[chave] is { } valor && !string.IsNullOrWhiteSpace(valor)
            ? valor
            : throw new InvalidOperationException($"Configuração obrigatória ausente: {chave.Replace(":", "__")}.");
}
