using Condominio.Application.Interfaces.Repositories;
using Condominio.Domain.Entities;
using Condominio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Repositories;

public sealed class ApartamentoRepository(CondominioDbContext context)
    : IApartamentoRepository
{
    public async Task<IReadOnlyList<Apartamento>> ListarPorEdificioAsync(
        int codigoEdificio,
        CancellationToken cancellationToken = default)
    {
        return await context.Apartamentos
            .AsNoTracking()
            .Include(a => a.Edificio)
            .Where(a => a.CodigoEdificio == codigoEdificio)
            .OrderBy(a => a.Andar)
            .ThenBy(a => a.Codigo)
            .ToListAsync(cancellationToken);
    }

    public Task<Apartamento?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        return context.Apartamentos
            .Include(a => a.Edificio)
            .SingleOrDefaultAsync(
                a => a.Codigo == codigo,
                cancellationToken);
    }

    public Task<bool> ExisteAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        return context.Apartamentos
            .AnyAsync(a => a.Codigo == codigo, cancellationToken);
    }

    public Task<bool> PossuiPagamentosAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default)
    {
        return context.PagamentosCondominio
            .AnyAsync(
                p => p.CodigoApartamento == codigoApartamento,
                cancellationToken);
    }

    public void Adicionar(Apartamento apartamento)
    {
        context.Apartamentos.Add(apartamento);
    }

    public void Remover(Apartamento apartamento)
    {
        context.Apartamentos.Remove(apartamento);
    }
}