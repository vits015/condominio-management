using Condominio.Application.DTOs.Edificios;
using Condominio.Application.Exceptions;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;
using Condominio.Domain.Entities;

namespace Condominio.Application.Services;

public sealed class EdificioService(
    IEdificioRepository edificioRepository,
    ICidadeRepository cidadeRepository,
    IUnitOfWork unitOfWork) : IEdificioService
{
    public async Task AtualizarAsync(int codigo, AtualizarEdificioDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);
        var edificio = await ObterEdificioObrigatorioAsync(codigo, cancellationToken);
        if(edificio.CodigoCidade != dto.CodigoCidade)
        {
            await ValidarCidadeAsync(dto.CodigoCidade, cancellationToken);
        }

        if (dto.Andares < edificio.Andares)
        {
            var maiorAndarOcupado = await edificioRepository
                .ObterMaiorAndarOcupadoAsync(codigo, cancellationToken);

            if (maiorAndarOcupado.HasValue &&
                dto.Andares < maiorAndarOcupado.Value)
            {
                throw new RegraNegocioException(
                    $"Não é possível reduzir a quantidade de andares para " +
                    $"{dto.Andares}, pois existem apartamentos cadastrados " +
                    $"até o {maiorAndarOcupado.Value}º andar.");
            }
        }

        edificio.Atualizar(
            dto.Nome,
            dto.Andares,
            dto.CodigoCidade);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> CriarAsync(CriarEdificioDto dto, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await ValidarCidadeAsync(dto.CodigoCidade, cancellationToken);

        var edificio = new Edificio(
            dto.Nome,
            dto.Andares,
            dto.CodigoCidade);

        edificioRepository.Adicionar(edificio);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return edificio.Codigo;
    }

    public async Task<IReadOnlyList<EdificioDto>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        var edificios = await edificioRepository.ListarAsync(cancellationToken);
        return edificios
            .Select(MapearParaDto)
            .ToList();
    }

    public async Task<EdificioDto?> ObterPorCodigoAsync(int codigo, CancellationToken cancellationToken = default)
    {
        var edificio = await edificioRepository.ObterPorCodigoAsync(
            codigo, cancellationToken);

        return edificio != null ? MapearParaDto(edificio) : null;
    }

    public async Task RemoverAsync(
        int codigo,
        CancellationToken cancellationToken = default)
    {
        var edificio = await ObterEdificioObrigatorioAsync(
            codigo, cancellationToken);

        var possuiApartamentos = await edificioRepository
            .PossuiApartamentosAsync(codigo, cancellationToken);

        if (possuiApartamentos)
        {
            throw new RegraNegocioException(
                "Não é possível excluir um edifício que possui apartamentos vinculados.");
        }

        edificioRepository.Remover(edificio);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidarCidadeAsync(
    int codigoCidade,
    CancellationToken cancellationToken)
    {
        var cidadeExiste = await cidadeRepository
            .ExisteAsync(codigoCidade, cancellationToken);

        if (!cidadeExiste)
        {
            throw new RecursoNaoEncontradoException(
                "A cidade informada não foi encontrada.");
        }
    }

    private async Task<Edificio> ObterEdificioObrigatorioAsync(
        int codigo,
        CancellationToken cancellationToken)
    {
        return await edificioRepository.ObterPorCodigoAsync(
            codigo, cancellationToken)
            ?? throw new RecursoNaoEncontradoException(
                "O edifício informado não foi encontrado.");
    }

    private static EdificioDto MapearParaDto(Edificio edificio)
    {
        return new EdificioDto(
            edificio.Codigo,
            edificio.Nome,
            edificio.Andares,
            edificio.CodigoCidade,
            edificio.Cidade.Nome,
            edificio.Cidade.Estado);
    }
}
