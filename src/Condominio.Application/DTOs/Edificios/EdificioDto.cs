namespace Condominio.Application.DTOs.Edificios;

public sealed record EdificioDto(
    int Codigo,
    string Nome,
    int Andares,
    int CodigoCidade,
    string NomeCidade,
    string Estado);