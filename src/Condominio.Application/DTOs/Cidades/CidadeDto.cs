namespace Condominio.Application.DTOs.Cidades;

public sealed record CidadeDto(
    int Codigo,
    string Nome,
    string Estado);