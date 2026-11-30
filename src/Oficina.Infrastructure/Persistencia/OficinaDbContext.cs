using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.Infrastructure.Persistencia;

public sealed class OficinaDbContext(DbContextOptions<OficinaDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<ItemEstoque> ItensEstoque => Set<ItemEstoque>();

    public DbSet<OrdemServico> OrdensServico => Set<OrdemServico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OficinaDbContext).Assembly);

        // O domínio gera os Ids. Sem isto o EF trata filhos novos de um agregado como já existentes.
        var entidades = modelBuilder.Model.GetEntityTypes().Where(t => typeof(Entidade).IsAssignableFrom(t.ClrType));
        foreach (var tipo in entidades.ToList())
            modelBuilder.Entity(tipo.ClrType).Property(nameof(Entidade.Id)).ValueGeneratedNever();
    }
}

/// <summary>Usada apenas pelo dotnet-ef para gerar migrations; não conecta ao banco.</summary>
internal sealed class FabricaDeDesign : IDesignTimeDbContextFactory<OficinaDbContext>
{
    public OficinaDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<OficinaDbContext>().UseNpgsql("Host=localhost;Database=oficina").Options);
}
