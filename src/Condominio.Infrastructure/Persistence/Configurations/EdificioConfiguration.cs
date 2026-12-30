using Condominio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condominio.Infrastructure.Persistence.Configurations;

public class EdificioConfiguration : IEntityTypeConfiguration<Edificio>
{
    public void Configure(EntityTypeBuilder<Edificio> builder)
    {
        builder.ToTable("TABELA_EDIFICIO");

        builder.HasKey(e => e.Codigo)
            .HasName("PK_TABELA_EDIFICIO");
        builder.Property(e => e.Codigo)
            .HasColumnName("CODIGO_EDIFICIO")
            .UseIdentityColumn();

        builder.Property(e => e.Nome)
            .HasColumnName("NOME_EDIFICIO")
            .HasMaxLength(50)
            .IsUnicode(false)
            .IsRequired();

        builder.Property(e => e.Andares)
            .HasColumnName("ANDARES");

        builder.Property(e => e.CodigoCidade)
            .HasColumnName("CODIGO_CIDADE");

        builder.HasOne(e => e.Cidade)            
            .WithMany(c => c.Edificios)
            .HasForeignKey(e => e.CodigoCidade)
            .HasConstraintName("FK_TABELA_EDIFICIO_TABELA_CIDADE")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
