using Condominio.Application.DTOs.Ranking;

namespace Condominio.Application.Interfaces.Services;

public interface IRankingService
{
    Task<IReadOnlyList<RankingCondominioDto>> ObterRankingAsync(
        DateTime dataInicio,
        DateTime dataTermino,
        CancellationToken cancellationToken = default);
}