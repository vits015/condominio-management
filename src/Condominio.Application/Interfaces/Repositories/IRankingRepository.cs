using Condominio.Application.DTOs.Ranking;

namespace Condominio.Application.Interfaces.Repositories;

public interface IRankingRepository
{
    Task<IReadOnlyList<RankingCondominioDto>> ObterRankingAsync(
        DateTime dataInicio,
        DateTime dataTermino,
        CancellationToken cancellationToken = default);
}