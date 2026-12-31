using Condominio.Application.Interfaces.Repositories;
using Condominio.Domain.Entities;
using Condominio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Repositories;

public sealed class CidadeRepository(CondominioDbContext context)
    : ICidadeRepository
{
    public async Task<IReadOnlyList<Cidade>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Cidades
            .AsNoTracking()
            .OrderBy(c => c.Nome)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExisteAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        return context.Cidades
            .AnyAsync(c => c.Codigo == codigo, cancellationToken);
    }
}