namespace Condominio.Application.DTOs.Pagamentos;

public sealed record PagamentoDto(
    int Codigo,
    int CodigoApartamento,
    DateTime DataPagamento,
    decimal ValorPagamento);