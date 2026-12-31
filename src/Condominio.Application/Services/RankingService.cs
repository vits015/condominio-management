using Condominio.Application.DTOs.Ranking;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;

namespace Condominio.Application.Services;

public sealed class RankingService(
    IRankingRepository rankingRepository) : IRankingService
{
    private static readonly DateTime DataMinima = new(1900, 1, 1);
    private static readonly DateTime DataMaxima = new(2079, 6, 6);

    public Task<IReadOnlyList<RankingCondominioDto>> ObterRankingAsync(
        DateTime dataInicio,
        DateTime dataTermino,
        CancellationToken cancellationToken = default)
    {
        dataInicio = dataInicio.Date;
        dataTermino = dataTermino.Date;

        ValidarPeriodo(dataInicio, dataTermino);

        return rankingRepository.ObterRankingAsync(
            dataInicio,
            dataTermino,
            cancellationToken);
    }

    private static void ValidarPeriodo(
        DateTime dataInicio,
        DateTime dataTermino)
    {
        if (dataInicio < DataMinima || dataInicio > DataMaxima)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dataInicio),
                dataInicio,
                "A data inicial está fora do período permitido.");
        }

        if (dataTermino < DataMinima || dataTermino > DataMaxima)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dataTermino),
                dataTermino,
                "A data final está fora do período permitido.");
        }

        if (dataInicio > dataTermino)
        {
            throw new ArgumentException(
                "A data inicial não pode ser superior à data final.",
                nameof(dataInicio));
        }
    }
}