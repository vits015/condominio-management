using Condominio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condominio.Infrastructure.Persistence.Configurations;

public class CidadeConfiguration : IEntityTypeConfiguration<Cidade>
{
    public void Configure(EntityTypeBuilder<Cidade> builder)
    {
        builder.ToTable("TABELA_CIDADE");

        builder.HasKey(c => c.Codigo)
            .HasName("PK_TABELA_CIDADE");
        builder.Property(c => c.Codigo)
            .HasColumnName("CODIGO_CIDADE")
            .UseIdentityColumn();

        builder.Property(c => c.Nome)
            .HasColumnName("NOME_CIDADE")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(c => c.Estado)
            .HasColumnName("ESTADO")
            .IsUnicode(false)
            .HasMaxLength(2)
            .IsFixedLength()
            .IsRequired();
    }
}