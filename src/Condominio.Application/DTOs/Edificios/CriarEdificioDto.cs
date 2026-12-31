namespace Condominio.Application.DTOs.Edificios;

public sealed record CriarEdificioDto(
    string Nome,
    int Andares,
    int CodigoCidade);