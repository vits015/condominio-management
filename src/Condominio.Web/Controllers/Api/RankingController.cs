using Condominio.Application.DTOs.Ranking;
using Condominio.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Condominio.Web.Controllers.Api;

[ApiController]
[Route("api/ranking")]
public sealed class RankingController(IRankingService rankingService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<IReadOnlyList<RankingCondominioDto>>> ObterRanking(
        [FromQuery, BindRequired] DateTime dataInicio,
        [FromQuery, BindRequired] DateTime dataTermino,
        CancellationToken cancellationToken)
    {
        var ranking = await rankingService.ObterRankingAsync(
            dataInicio,
            dataTermino,
            cancellationToken);

        return Ok(ranking);
    }
}