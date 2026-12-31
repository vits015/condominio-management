using Condominio.Application.DTOs.Apartamentos;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;
using Condominio.Domain.Entities;
using Condominio.Application.Exceptions;

namespace Condominio.Application.Services;

public sealed class ApartamentoService(
    IApartamentoRepository apartamentoRepository,
    IEdificioRepository edificioRepository,
    IUnitOfWork unitOfWork) : IApartamentoService
{
    public async Task<IReadOnlyList<ApartamentoDto>> ListarPorEdificioAsync(
        int codigoEdificio,
        CancellationToken cancellationToken = default)
    {
        var apartamentos = await apartamentoRepository
            .ListarPorEdificioAsync(codigoEdificio, cancellationToken);

        return apartamentos
            .Select(MapearParaDto)
            .ToList();
    }

    public async Task<ApartamentoDto?> ObterPorCodigoAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        var apartamento = await apartamentoRepository
            .ObterPorCodigoAsync(codigo, cancellationToken);

        return apartamento is null ? null : MapearParaDto(apartamento);
    }

    public async Task<int> CriarAsync(
        CriarApartamentoDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await ValidarEdificioEAndarAsync(
            dto.CodigoEdificio,
            dto.Andar,
            cancellationToken);

        var apartamento = new Apartamento(
            dto.CodigoEdificio,
            dto.Metragem,
            dto.Andar,
            dto.NumeroQuartos);

        apartamentoRepository.Adicionar(apartamento);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return apartamento.Codigo;
    }

    public async Task AtualizarAsync(
        int codigo,
        AtualizarApartamentoDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var apartamento = await ObterApartamentoObrigatorioAsync(
            codigo, cancellationToken);

        if (apartamento.CodigoEdificio != dto.CodigoEdificio)
        {
            await ValidarEdificioEAndarAsync(
                dto.CodigoEdificio,
                dto.Andar,
                cancellationToken);
        }
        else
        {
            ValidarAndar(apartamento.Edificio, dto.Andar);
        }

        apartamento.Atualizar(
            dto.CodigoEdificio,
            dto.Metragem,
            dto.Andar,
            dto.NumeroQuartos);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        var apartamento = await ObterApartamentoObrigatorioAsync(
            codigo, cancellationToken);

        var possuiPagamentos = await apartamentoRepository
            .PossuiPagamentosAsync(codigo, cancellationToken);

        if (possuiPagamentos)
        {
            throw new RegraNegocioException(
                "Não é possível excluir um apartamento que possui pagamentos vinculados.");
        }

        apartamentoRepository.Remover(apartamento);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Apartamento> ObterApartamentoObrigatorioAsync(
        int codigo,
        CancellationToken cancellationToken)
    {
        return await apartamentoRepository
            .ObterPorCodigoAsync(codigo, cancellationToken)
            ?? throw new RecursoNaoEncontradoException(
                "O apartamento informado não foi encontrado.");
    }

    private async Task ValidarEdificioEAndarAsync(
        int codigoEdificio,
        int andar,
        CancellationToken cancellationToken)
    {
        var edificio = await edificioRepository
            .ObterPorCodigoAsync(codigoEdificio, cancellationToken)
            ?? throw new RecursoNaoEncontradoException(
                "O edifício informado não foi encontrado.");

        ValidarAndar(edificio, andar);
    }

    private static void ValidarAndar(Edificio edificio, int andar)
    {
        if (!edificio.PossuiAndar(andar))
        {
            throw new RegraNegocioException(
                $"O andar informado deve estar entre 0 e {edificio.Andares}.");
        }
    }

    private static ApartamentoDto MapearParaDto(Apartamento apartamento)
    {
        return new ApartamentoDto(
            apartamento.Codigo,
            apartamento.CodigoEdificio,
            apartamento.Edificio.Nome,
            apartamento.Metragem,
            apartamento.Andar,
            apartamento.NumeroQuartos);
    }
}