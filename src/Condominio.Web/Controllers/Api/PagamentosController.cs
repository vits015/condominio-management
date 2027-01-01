using Condominio.Application.DTOs.Pagamentos;
using Condominio.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Condominio.Web.Controllers.Api;

[ApiController]
[Route("api/pagamentos")]
public sealed class PagamentosController(IPagamentoService pagamentoService)
    : ControllerBase
{
    [HttpGet("~/api/apartamentos/{codigoApartamento:int}/pagamentos")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PagamentoDto>>> ListarPorApartamento(
    int codigoApartamento,
    CancellationToken cancellationToken)
    {
        var pagamentos = await pagamentoService
            .ListarPorApartamentoAsync(codigoApartamento, cancellationToken);

        return Ok(pagamentos);
    }

    [HttpGet("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagamentoDto>> ObterPorCodigo(
        int codigo,
        CancellationToken cancellationToken)
    {
        var pagamento = await pagamentoService.ObterPorCodigoAsync(codigo, cancellationToken);
        if (pagamento is null)
            return NotFound();
        return Ok(pagamento);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarPagamentoDto dto,
        CancellationToken cancellationToken)
    {
        var codigo = await pagamentoService.CriarAsync(dto, cancellationToken);
        return CreatedAtAction(
            nameof(ObterPorCodigo),
            new { codigo },
            new { codigo });
    }

    [HttpPut("{codigo:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(
        int codigo,
        [FromBody] AtualizarPagamentoDto dto,
        CancellationToken cancellationToken)
    {
        await pagamentoService.AtualizarAsync(codigo, dto, cancellationToken);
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
        await pagamentoService.RemoverAsync(codigo, cancellationToken);
        return NoContent();
    }

}
