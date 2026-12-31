namespace Condominio.Application.DTOs.Apartamentos;

public sealed record CriarApartamentoDto(
    int CodigoEdificio,
    decimal Metragem,
    int Andar,
    int NumeroQuartos);