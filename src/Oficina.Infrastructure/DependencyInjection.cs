using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Application.Atendimento;
using Oficina.Application.Auth;
using Oficina.Application.Cadastro;
using Oficina.Application.Catalogo;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Atendimento;
using Oficina.Infrastructure.Notificacoes;
using Oficina.Infrastructure.Persistencia;
using Oficina.Infrastructure.Persistencia.Repositorios;
using Oficina.Infrastructure.Seguranca;

namespace Oficina.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AdicionarInfraestrutura(this IServiceCollection servicos, IConfiguration config)
    {
        var conexao = config.Obrigatorio("ConnectionStrings:Oficina");
        servicos.AddDbContext<OficinaDbContext>(o => o.UseNpgsql(conexao));

        // Lidas aqui para a aplicação falhar na inicialização quando faltar um segredo.
        servicos.AddSingleton(OpcoesJwt.Ler(config));
        servicos.AddSingleton(OpcoesAdmin.Ler(config));

        servicos.AddSingleton(TimeProvider.System);
        servicos.AddSingleton<IGeradorToken, GeradorTokenJwt>();
        servicos.AddSingleton<IVerificadorSenha, VerificadorSenha>();

        servicos.AddScoped<IUnitOfWork, UnitOfWork>();
        servicos.AddScoped<IDespachanteEventos, DespachanteEventos>();
        servicos.AddScoped<SeedAdministrador>();
        servicos.AddScoped<IUsuarioRepository, UsuarioRepository>();
        servicos.AddScoped<IClienteRepository, ClienteRepository>();
        servicos.AddScoped<IVeiculoRepository, VeiculoRepository>();
        servicos.AddScoped<IServicoCatalogoRepository, ServicoCatalogoRepository>();
        servicos.AddScoped<IItemEstoqueRepository, ItemEstoqueRepository>();
        servicos.AddScoped<IOrdemServicoRepository, OrdemServicoRepository>();
        servicos.AddScoped<IConsultaOrdemServico, ConsultaOrdemServico>();
        servicos.AddSingleton<INotificadorCliente, NotificadorLog>();
        servicos.AddScoped<IManipuladorEvento<OrcamentoGerado>, NotificarOrcamentoGerado>();
        return servicos;
    }
}
