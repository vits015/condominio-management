using Condominio.Application.DTOs.Apartamentos;
using Condominio.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Condominio.Web.Controllers.Api;

[ApiController]
[Route("api/apartamentos")]
public sealed class ApartamentosController(IApartamentoService apartamentoService)
    : ControllerBase
{
    [HttpGet("~/api/edificios/{codigoEdificio:int}/apartamentos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ApartamentoDto>>> ListarPorEdificio(
        int codigoEdificio,
        CancellationToken cancellationToken)
    {
        var apartamentos = await apartamentoService.ListarPorEdificioAsync(codigoEdificio, cancellationToken);
        return Ok(apartamentos);
    }

    [HttpGet("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApartamentoDto>> ObterPorCodigo(
        int codigo,
        CancellationToken cancellationToken)
    {
        var apartamento = await apartamentoService.ObterPorCodigoAsync(codigo, cancellationToken);
        if (apartamento is null)
            return NotFound();
        return Ok(apartamento);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarApartamentoDto dto,
        CancellationToken cancellationToken)
    {
        var codigo = await apartamentoService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(
            nameof(ObterPorCodigo),
            new { codigo },
            new { codigo });
    }

    [HttpPut("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Atualizar(
        int codigo,
        [FromBody] AtualizarApartamentoDto dto,
        CancellationToken cancellationToken)
    {
        await apartamentoService.AtualizarAsync(codigo, dto, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Remover(
        int codigo,
        CancellationToken cancellationToken)
    {
        await apartamentoService.RemoverAsync(codigo, cancellationToken);
        return NoContent();
    }
}
