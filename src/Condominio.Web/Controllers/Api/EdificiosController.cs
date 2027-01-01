using Condominio.Application.DTOs.Edificios;
using Condominio.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Condominio.Web.Controllers.Api;

[ApiController]
[Route("api/edificios")]
public sealed class EdificiosController(IEdificioService edificioService)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EdificioDto>>> Listar(
        CancellationToken cancellationToken)
    {
        var edificios = await edificioService.ListarAsync(cancellationToken);
        return Ok(edificios);
    }

    [HttpGet("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EdificioDto>> ObterPorCodigo(
        int codigo,
        CancellationToken cancellationToken)
    {
        var edificio = await edificioService.ObterPorCodigoAsync(codigo, cancellationToken);
        if (edificio is null)
            return NotFound();
        return Ok(edificio);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarEdificioDto dto,
        CancellationToken cancellationToken)
    {
        var codigo = await edificioService.CriarAsync(
            dto, cancellationToken);
        //analisar frombody e newnew { codigo } para ver se é melhor criar um dto de retorno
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
        [FromBody] AtualizarEdificioDto dto,
        CancellationToken cancellationToken)
    {
        await edificioService.AtualizarAsync(
            codigo, dto, cancellationToken);
    //analisar noContent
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
        await edificioService.RemoverAsync(
            codigo, cancellationToken);

        return NoContent();
    }
}
