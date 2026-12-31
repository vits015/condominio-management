using Condominio.Application.DTOs.Pagamentos;
using Condominio.Application.Exceptions;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;
using Condominio.Domain.Entities;

namespace Condominio.Application.Services;

public sealed class PagamentoService(
    IPagamentoRepository pagamentoRepository,
    IApartamentoRepository apartamentoRepository,
    IUnitOfWork unitOfWork) : IPagamentoService
{
    public async Task<IReadOnlyList<PagamentoDto>> ListarPorApartamentoAsync(
        int codigoApartamento,
        CancellationToken cancellationToken = default)
    {
        var pagamentos = await pagamentoRepository
            .ListarPorApartamentoAsync(
                codigoApartamento,
                cancellationToken);

        return pagamentos
            .Select(MapearParaDto)
            .ToList();
    }

    public async Task<PagamentoDto?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        var pagamento = await pagamentoRepository
            .ObterPorCodigoAsync(codigo, cancellationToken);

        return pagamento is null ? null : MapearParaDto(pagamento);
    }

    public async Task<int> CriarAsync(
        CriarPagamentoDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await ValidarApartamentoAsync(
            dto.CodigoApartamento,
            cancellationToken);

        var pagamento = new PagamentoCondominio(
            dto.CodigoApartamento,
            dto.DataPagamento,
            dto.ValorPagamento);

        pagamentoRepository.Adicionar(pagamento);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return pagamento.Codigo;
    }

    public async Task AtualizarAsync(
        int codigo,
        AtualizarPagamentoDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var pagamento = await ObterPagamentoObrigatorioAsync(
            codigo,
            cancellationToken);

        if (pagamento.CodigoApartamento != dto.CodigoApartamento)
        {
            await ValidarApartamentoAsync(
                dto.CodigoApartamento,
                cancellationToken);
        }

        pagamento.Atualizar(
            dto.CodigoApartamento,
            dto.DataPagamento,
            dto.ValorPagamento);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        var pagamento = await ObterPagamentoObrigatorioAsync(
            codigo,
            cancellationToken);

        pagamentoRepository.Remover(pagamento);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidarApartamentoAsync(
        int codigoApartamento,
        CancellationToken cancellationToken)
    {
        var apartamentoExiste = await apartamentoRepository
            .ExisteAsync(codigoApartamento, cancellationToken);

        if (!apartamentoExiste)
        {
            throw new RecursoNaoEncontradoException(
                "O apartamento informado não foi encontrado.");
        }
    }

    private async Task<PagamentoCondominio> ObterPagamentoObrigatorioAsync(
        int codigo,
        CancellationToken cancellationToken)
    {
        return await pagamentoRepository
            .ObterPorCodigoAsync(codigo, cancellationToken)
            ?? throw new RecursoNaoEncontradoException(
                "O pagamento informado não foi encontrado.");
    }

    private static PagamentoDto MapearParaDto(
        PagamentoCondominio pagamento)
    {
        return new PagamentoDto(
            pagamento.Codigo,
            pagamento.CodigoApartamento,
            pagamento.DataPagamento,
            pagamento.ValorPagamento);
    }
}