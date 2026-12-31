using Condominio.Domain.Entities;

namespace Condominio.Application.Interfaces.Repositories;

public interface IEdificioRepository
{
    Task<IReadOnlyList<Edificio>> ListarAsync(
        CancellationToken cancellationToken = default);
    Task<Edificio?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);
    void Adicionar(
        Edificio edificio);
    void Remover(
        Edificio edificio);
    Task<bool> PossuiApartamentosAsync(int codigoEdificio,
        CancellationToken cancellationToken = default);
    Task<int?>ObterMaiorAndarOcupadoAsync(int codigoEdificio,
        CancellationToken cancellationToken = default);    
}