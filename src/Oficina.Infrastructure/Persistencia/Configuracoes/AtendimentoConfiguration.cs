using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.Infrastructure.Persistencia.Configuracoes;

internal sealed class ConversorDinheiro() : ValueConverter<Dinheiro, decimal>(d => d.Valor, v => Dinheiro.De(v));

internal sealed class OrdemServicoConfiguration : IEntityTypeConfiguration<OrdemServico>
{
    public void Configure(EntityTypeBuilder<OrdemServico> builder)
    {
        builder.ToTable("OrdensServico");
        builder.Ignore(o => o.Eventos);
        builder.Ignore(o => o.OrcamentoAtual);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.CodigoAcompanhamento).HasMaxLength(32);
        builder.HasIndex(o => o.CodigoAcompanhamento).IsUnique();
        builder.HasIndex(o => new { o.Status, o.CriadaEm });
        builder.Property(o => o.Revisao);
        builder.Property(o => o.CriadaEm);
        builder.Property(o => o.InicioExecucaoEm);
        builder.Property(o => o.FinalizadaEm);
        builder.Property(o => o.EntregueEm);
        builder.Property<uint>("RowVersion").IsRowVersion();

        builder.HasOne<Cliente>().WithMany().HasForeignKey(o => o.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Veiculo>().WithMany().HasForeignKey(o => o.VeiculoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Servicos).WithOne().HasForeignKey(l => l.OrdemServicoId);
        builder.HasMany(o => o.Pecas).WithOne().HasForeignKey(l => l.OrdemServicoId);
        builder.HasMany(o => o.Orcamentos).WithOne().HasForeignKey(o => o.OrdemServicoId);
        builder.HasMany(o => o.Historico).WithOne().HasForeignKey(h => h.OrdemServicoId);

        foreach (var navegacao in new[] { "Servicos", "Pecas", "Orcamentos", "Historico" })
            builder.Navigation(navegacao).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class LinhaServicoConfiguration : IEntityTypeConfiguration<LinhaServico>
{
    public void Configure(EntityTypeBuilder<LinhaServico> builder)
    {
        builder.ToTable("OrdemServicoServicos");
        builder.Property(l => l.Descricao).HasMaxLength(150);
        builder.Property(l => l.Quantidade);
        builder.Property(l => l.PrecoUnitario).HasConversion<ConversorDinheiro>().HasPrecision(12, 2);
        builder.HasIndex(l => new { l.OrdemServicoId, l.ServicoId }).IsUnique();
        builder.HasOne<ServicoCatalogo>().WithMany().HasForeignKey(l => l.ServicoId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class LinhaPecaConfiguration : IEntityTypeConfiguration<LinhaPeca>
{
    public void Configure(EntityTypeBuilder<LinhaPeca> builder)
    {
        builder.ToTable("OrdemServicoPecas");
        builder.Property(l => l.Descricao).HasMaxLength(150);
        builder.Property(l => l.Quantidade);
        builder.Property(l => l.PrecoUnitario).HasConversion<ConversorDinheiro>().HasPrecision(12, 2);
        builder.HasIndex(l => new { l.OrdemServicoId, l.ItemEstoqueId }).IsUnique();
        builder.HasOne<ItemEstoque>().WithMany()
            .HasForeignKey(l => l.ItemEstoqueId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrcamentoConfiguration : IEntityTypeConfiguration<Orcamento>
{
    public void Configure(EntityTypeBuilder<Orcamento> builder)
    {
        builder.ToTable("Orcamentos");
        builder.Property(o => o.Total).HasConversion<ConversorDinheiro>().HasPrecision(12, 2);
        builder.Property(o => o.Situacao).HasConversion<string>().HasMaxLength(10);
        builder.Property(o => o.GeradoEm);
        builder.Property(o => o.DecididoEm);
        builder.Property(o => o.MotivoRejeicao).HasMaxLength(500);
        builder.HasIndex(o => new { o.OrdemServicoId, o.Numero }).IsUnique();
        builder.HasMany(o => o.Linhas).WithOne().HasForeignKey(l => l.OrcamentoId);
        builder.Navigation(o => o.Linhas).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class LinhaOrcamentoConfiguration : IEntityTypeConfiguration<LinhaOrcamento>
{
    public void Configure(EntityTypeBuilder<LinhaOrcamento> builder)
    {
        builder.ToTable("OrcamentoLinhas");
        builder.Ignore(l => l.Subtotal);
        builder.Property(l => l.Tipo).HasConversion<string>().HasMaxLength(10);
        // Referência sem chave estrangeira: é a fotografia de um serviço ou de uma peça.
        builder.Property(l => l.ReferenciaId);
        builder.Property(l => l.Descricao).HasMaxLength(150);
        builder.Property(l => l.Quantidade);
        builder.Property(l => l.PrecoUnitario).HasConversion<ConversorDinheiro>().HasPrecision(12, 2);
    }
}

internal sealed class HistoricoStatusConfiguration : IEntityTypeConfiguration<HistoricoStatus>
{
    public void Configure(EntityTypeBuilder<HistoricoStatus> builder)
    {
        builder.ToTable("OrdemServicoHistorico");
        builder.Property(h => h.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.OcorridoEm);
        builder.HasIndex(h => new { h.OrdemServicoId, h.Sequencia }).IsUnique();
    }
}
