namespace Condominio.Application.DTOs.Pagamentos;

public sealed record AtualizarPagamentoDto(
    int CodigoApartamento,
    DateTime DataPagamento,
    decimal ValorPagamento);