using Condominio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condominio.Infrastructure.Persistence.Configurations;
public class ApartamentoConfiguration : IEntityTypeConfiguration<Apartamento>
{
    public void Configure(EntityTypeBuilder<Apartamento> builder)
    {
        builder.ToTable("TABELA_APARTAMENTO");        

        builder.HasKey(a => a.Codigo)
            .HasName("PK_TABELA_APARTAMENTO");

        builder.Property(a => a.Codigo)
            .HasColumnName("CODIGO_APARTAMENTO")
            .UseIdentityColumn();

        builder.Property(a => a.CodigoEdificio)
            .HasColumnName("CODIGO_EDIFICIO");

        builder.Property(a => a.Metragem)
            .HasColumnName("METRAGEM")
            .HasPrecision(18, 2);

        builder.Property(a => a.Andar)
            .HasColumnName("ANDAR");

        builder.Property(a => a.NumeroQuartos)
            .HasColumnName("NUMERO_QUARTOS")
            .IsRequired();

        builder.HasOne(a => a.Edificio)
            .WithMany(e => e.Apartamentos)
            .HasForeignKey(a => a.CodigoEdificio)
            .HasConstraintName("FK_TABELA_APARTAMENTO_TABELA_EDIFICIO")
            .OnDelete(DeleteBehavior.Restrict);

    }
}

