using Condominio.Application.Interfaces;
using Condominio.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Persistence.Context;

public class CondominioDbContext : DbContext, IUnitOfWork
{
    public CondominioDbContext(DbContextOptions<CondominioDbContext> options)
        : base(options)
    {
    }

    public DbSet<Cidade> Cidades => Set<Cidade>();
    public DbSet<Edificio> Edificios => Set<Edificio>();
    public DbSet<Apartamento> Apartamentos => Set<Apartamento>();
    public DbSet<PagamentoCondominio> PagamentosCondominio => Set<PagamentoCondominio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CondominioDbContext).Assembly);
    }
}