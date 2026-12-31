using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Interfaces.Services;
using Condominio.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Condominio.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ICidadeService, CidadeService>();
        services.AddScoped<IEdificioService, EdificioService>();
        services.AddScoped<IApartamentoService, ApartamentoService>();
        services.AddScoped<IPagamentoService, PagamentoService>();
        services.AddScoped<IRankingService, RankingService>();

        return services;
    }
}