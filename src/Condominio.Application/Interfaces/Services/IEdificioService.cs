using Condominio.Application.DTOs.Edificios;

namespace Condominio.Application.Interfaces.Services;

public interface IEdificioService
{
    Task<IReadOnlyList<EdificioDto>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<EdificioDto?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    Task<int> CriarAsync(
        CriarEdificioDto dto,
        CancellationToken cancellationToken = default);

    Task AtualizarAsync(
        int codigo,
        AtualizarEdificioDto dto,
        CancellationToken cancellationToken = default);

    Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default);
}