using Condominio.Application.DTOs.Pagamentos;

namespace Condominio.Application.Interfaces.Services;

public interface IPagamentoService
{
    Task<IReadOnlyList<PagamentoDto>> ListarPorApartamentoAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default);

    Task<PagamentoDto?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    Task<int> CriarAsync(
        CriarPagamentoDto dto,
        CancellationToken cancellationToken = default);

    Task AtualizarAsync(
        int codigo,
        AtualizarPagamentoDto dto,
        CancellationToken cancellationToken = default);

    Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default);
}