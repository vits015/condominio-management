using Condominio.Application.DTOs.Cidades;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;

namespace Condominio.Application.Services;

public sealed class CidadeService(ICidadeRepository cidadeRepository)
    : ICidadeService
{        
    public async Task<IReadOnlyList<CidadeDto>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        var cidades = await cidadeRepository.ListarAsync(cancellationToken);

        return cidades
            .Select(c => new CidadeDto(
                c.Codigo,
                c.Nome,
                c.Estado))
            .ToList();
    }
}
