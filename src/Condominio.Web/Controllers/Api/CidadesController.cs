using Condominio.Application.Interfaces.Services;
using Condominio.Application.DTOs.Cidades;
using Microsoft.AspNetCore.Mvc;

namespace Condominio.Web.Controllers.Api;

[ApiController]
[Route("api/cidades")]
public sealed class CidadesController(ICidadeService cidadeService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CidadeDto>>> Listar(
        CancellationToken cancellationToken)
    {
        var cidades = await cidadeService.ListarAsync(cancellationToken);
        return Ok(cidades);
    }

}
