using Condominio.Application.DTOs.Apartamentos;

namespace Condominio.Application.Interfaces.Services;

public interface IApartamentoService
{
    Task<IReadOnlyList<ApartamentoDto>> ListarPorEdificioAsync(
        int codigoEdificio,
        CancellationToken cancellationToken = default);

    Task<ApartamentoDto?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    Task<int> CriarAsync(
        CriarApartamentoDto dto,
        CancellationToken cancellationToken = default);

    Task AtualizarAsync(
        int codigo,
        AtualizarApartamentoDto dto,
        CancellationToken cancellationToken = default);

    Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default);
}