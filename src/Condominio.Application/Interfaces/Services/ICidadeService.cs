using Condominio.Application.DTOs.Cidades;

namespace Condominio.Application.Interfaces.Services;

public interface ICidadeService
{
    Task<IReadOnlyList<CidadeDto>> ListarAsync(
        CancellationToken cancellationToken = default);
}