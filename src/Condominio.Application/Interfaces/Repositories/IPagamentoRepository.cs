using Condominio.Domain.Entities;

namespace Condominio.Application.Interfaces.Repositories;

public interface IPagamentoRepository
{
    Task<IReadOnlyList<PagamentoCondominio>> ListarPorApartamentoAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default);

    Task<PagamentoCondominio?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default);

    void Adicionar(PagamentoCondominio pagamento);

    void Remover(PagamentoCondominio pagamento);
}