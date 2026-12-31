namespace Condominio.Application.DTOs.Ranking;

public sealed record RankingCondominioDto(
    int Posicao,
    int CodigoApartamento,
    int CodigoEdificio,
    string NomeEdificio,
    decimal Metragem,
    int Andar,
    int NumeroQuartos,
    string NomeCidade,
    string Estado,
    decimal TotalPago);