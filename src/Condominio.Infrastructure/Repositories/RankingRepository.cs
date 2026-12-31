using Condominio.Application.DTOs.Ranking;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Infrastructure.Persistence.Context;
using Condominio.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Repositories;

public sealed class RankingRepository(CondominioDbContext context)
    : IRankingRepository
{
    public async Task<IReadOnlyList<RankingCondominioDto>> ObterRankingAsync(
        DateTime dataInicio,
        DateTime dataTermino,
        CancellationToken cancellationToken = default)
    {
        var resultados = await context.Database
            .SqlQuery<RankingCondominioResult>(
                $"""
                EXEC dbo.sp_ranking_condominio
                    @dt_inicio = {dataInicio},
                    @dt_termino = {dataTermino}
                """)
            .ToListAsync(cancellationToken);

        return resultados
            .Select((resultado, indice) => new RankingCondominioDto(
                indice + 1,
                resultado.CodigoApartamento,
                resultado.CodigoEdificio,
                resultado.NomeEdificio,
                resultado.Metragem,
                resultado.Andar,
                resultado.NumeroQuartos,
                resultado.NomeCidade,
                resultado.Estado,
                resultado.TotalPago))
            .ToList();
    }
}