namespace Condominio.Application.DTOs.Apartamentos;

public sealed record AtualizarApartamentoDto(
    int CodigoEdificio,
    decimal Metragem,
    int Andar,
    int NumeroQuartos);