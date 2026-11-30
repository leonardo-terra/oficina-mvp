using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;

namespace Oficina.Infrastructure.Persistencia.Configuracoes;

internal sealed class ServicoCatalogoConfiguration : IEntityTypeConfiguration<ServicoCatalogo>
{
    public void Configure(EntityTypeBuilder<ServicoCatalogo> builder)
    {
        builder.ToTable("Servicos");
        builder.Ignore(s => s.Eventos);
        builder.Property(s => s.Nome).HasMaxLength(100);
        builder.Property(s => s.Descricao).HasMaxLength(500);
        builder.Property(s => s.Preco).HasConversion(d => d.Valor, v => Dinheiro.De(v)).HasPrecision(12, 2);
        // A unicidade sem diferenciar maiúsculas é um índice sobre lower("Nome"), criado na migration.
    }
}
