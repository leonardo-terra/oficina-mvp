using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Oficina.Domain.Cadastro;

namespace Oficina.Infrastructure.Persistencia.Configuracoes;

internal sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.Ignore(c => c.Eventos);
        builder.Property(c => c.Nome).HasMaxLength(150);
        builder.Property(c => c.Documento).HasConversion(d => d.Valor, v => Documento.Criar(v)).HasMaxLength(14);
        builder.HasIndex(c => c.Documento).IsUnique();
        builder.Property(c => c.Email).HasConversion(e => e.Valor, v => Email.Criar(v)).HasMaxLength(254);
        builder.Property(c => c.Telefone).HasMaxLength(20);
    }
}

internal sealed class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> builder)
    {
        builder.ToTable("Veiculos");
        builder.Ignore(v => v.Eventos);
        builder.Property(v => v.Placa).HasConversion(p => p.Valor, v => Placa.Criar(v)).HasMaxLength(7);
        builder.HasIndex(v => v.Placa).IsUnique();
        builder.Property(v => v.Marca).HasMaxLength(60);
        builder.Property(v => v.Modelo).HasMaxLength(60);
        builder.HasOne<Cliente>().WithMany().HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
    }
}
