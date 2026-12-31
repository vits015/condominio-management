using Condominio.Application.Interfaces.Repositories;
using Condominio.Domain.Entities;
using Condominio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Repositories
{
    public sealed class EdificioRepository(CondominioDbContext context)
        : IEdificioRepository
    {
        public void Adicionar(Edificio edificio)
        {
            context.Edificios.Add(edificio);
        }

        public async Task<IReadOnlyList<Edificio>> ListarAsync(CancellationToken cancellationToken = default)
        {
            return await context.Edificios
                .AsNoTracking()
                .Include(e => e.Cidade)
                .OrderBy(e => e.Nome)
                .ToListAsync(cancellationToken);
        }

        public Task<int?> ObterMaiorAndarOcupadoAsync(int codigoEdificio, CancellationToken cancellationToken = default)
        {
            return context.Apartamentos
                .Where(a => a.CodigoEdificio == codigoEdificio)
                .MaxAsync(a => (int?)a.Andar, cancellationToken);
        }

        public Task<Edificio?> ObterPorCodigoAsync(int codigo, CancellationToken cancellationToken = default)
        {
            return context.Edificios
                .Include(e => e.Cidade)
                .SingleOrDefaultAsync(e => e.Codigo == codigo, cancellationToken);
        }

        public Task<bool> PossuiApartamentosAsync(int codigoEdificio, CancellationToken cancellationToken = default)
        {
            return context.Apartamentos
                .AnyAsync(a => a.CodigoEdificio == codigoEdificio, cancellationToken);
        }

        public void Remover(Edificio edificio)
        {
            context.Edificios.Remove(edificio);
        }
    }
}
