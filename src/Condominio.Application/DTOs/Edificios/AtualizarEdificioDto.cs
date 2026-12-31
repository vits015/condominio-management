namespace Condominio.Application.DTOs.Edificios;

public sealed record AtualizarEdificioDto(
    string Nome,
    int Andares,
    int CodigoCidade);    