using Condominio.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Condominio.Infrastructure.Persistence.Configurations
{
    public class PagamentoCondominioConfiguration : IEntityTypeConfiguration<PagamentoCondominio>
    {
        public void Configure(EntityTypeBuilder<PagamentoCondominio> builder)
        {
            builder.ToTable("TABELA_PAGAMENTOS_CONDOMINIO");

            builder.HasKey(p => p.Codigo)
                .HasName("PK_TABELA_PAGAMENTOS_CONDOMINIO");

            builder.Property(p => p.Codigo)
                .HasColumnName("CODIGO_PAGAMENTO")
                .UseIdentityColumn();

            builder.Property(p => p.CodigoApartamento)
                .HasColumnName("CODIGO_APARTAMENTO");

            builder.Property(p => p.DataPagamento)
                .HasColumnName("DATA_PAGAMENTO")
                .HasColumnType("datetime");

            builder.Property(p => p.ValorPagamento)
                .HasColumnName("VALOR_PAGAMENTO")
                .HasPrecision(18, 2);

            builder.HasOne(p => p.Apartamento)
                .WithMany(a => a.Pagamentos)
                .HasForeignKey(p => p.CodigoApartamento)
                .HasConstraintName("FK_TABELA_PAGAMENTOS_CONDOMINIO_TABELA_APARTAMENTO")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
