using Condominio.Application.Interfaces.Repositories;
using Condominio.Domain.Entities;
using Condominio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Repositories;

public sealed class PagamentoRepository(CondominioDbContext context)
    : IPagamentoRepository
{
    public async Task<IReadOnlyList<PagamentoCondominio>> ListarPorApartamentoAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default)
    {
        return await context.PagamentosCondominio
            .AsNoTracking()
            .Where(p => p.CodigoApartamento == codigoApartamento)
            .OrderByDescending(p => p.DataPagamento)
            .ThenByDescending(p => p.Codigo)
            .ToListAsync(cancellationToken);
    }

    public Task<PagamentoCondominio?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        return context.PagamentosCondominio
            .SingleOrDefaultAsync(
                p => p.Codigo == codigo,
                cancellationToken);
    }

    public void Adicionar(PagamentoCondominio pagamento)
    {
        context.PagamentosCondominio.Add(pagamento);
    }

    public void Remover(PagamentoCondominio pagamento)
    {
        context.PagamentosCondominio.Remove(pagamento);
    }
}