using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.Infrastructure.Persistencia.Configuracoes;

internal sealed class ItemEstoqueConfiguration : IEntityTypeConfiguration<ItemEstoque>
{
    public void Configure(EntityTypeBuilder<ItemEstoque> builder)
    {
        builder.ToTable("ItensEstoque", t => t.HasCheckConstraint("CK_ItensEstoque_Saldo", "\"Saldo\" >= 0"));
        builder.Ignore(i => i.Eventos);
        builder.Property(i => i.Codigo).HasMaxLength(30);
        builder.HasIndex(i => i.Codigo).IsUnique();
        builder.Property(i => i.Nome).HasMaxLength(150);
        builder.Property(i => i.Tipo).HasConversion<string>().HasMaxLength(10);
        builder.Property(i => i.Preco).HasConversion(d => d.Valor, v => Dinheiro.De(v)).HasPrecision(12, 2);

        // Concorrência otimista sobre a coluna de sistema xmin do PostgreSQL.
        builder.Property<uint>("RowVersion").IsRowVersion();

        builder.HasMany(i => i.Movimentacoes).WithOne()
            .HasForeignKey(m => m.ItemEstoqueId).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(i => i.Movimentacoes).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class MovimentacaoEstoqueConfiguration : IEntityTypeConfiguration<MovimentacaoEstoque>
{
    public void Configure(EntityTypeBuilder<MovimentacaoEstoque> builder)
    {
        builder.ToTable("MovimentacoesEstoque");
        builder.Property(m => m.Tipo).HasConversion<string>().HasMaxLength(10);
        builder.Property(m => m.Motivo).HasMaxLength(200);
        builder.HasIndex(m => new { m.ItemEstoqueId, m.OcorridaEm });
    }
}
