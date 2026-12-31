using Condominio.Domain.Entities;

namespace Condominio.Application.Interfaces.Repositories;

public interface IApartamentoRepository
{
    Task<IReadOnlyList<Apartamento>> ListarPorEdificioAsync(
        int codigoEdificio,
        CancellationToken cancellationToken = default);

    Task<Apartamento?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    Task<bool> PossuiPagamentosAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default);

    void Adicionar(Apartamento apartamento);

    void Remover(Apartamento apartamento);
}