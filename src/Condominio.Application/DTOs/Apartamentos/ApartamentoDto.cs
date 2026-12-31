namespace Condominio.Application.DTOs.Apartamentos;

public sealed record ApartamentoDto(
    int Codigo,
    int CodigoEdificio,
    string NomeEdificio,
    decimal Metragem,
    int Andar,
    int NumeroQuartos);