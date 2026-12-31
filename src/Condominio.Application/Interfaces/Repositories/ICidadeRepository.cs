using Condominio.Domain.Entities;

namespace Condominio.Application.Interfaces.Repositories;

public interface ICidadeRepository
{
    Task<IReadOnlyList<Cidade>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExisteAsync(
        int codigo,
        CancellationToken cancellationToken = default);
}