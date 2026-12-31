namespace Condominio.Application.DTOs.Pagamentos;

public sealed record CriarPagamentoDto(
    int CodigoApartamento,
    DateTime DataPagamento,
    decimal ValorPagamento);