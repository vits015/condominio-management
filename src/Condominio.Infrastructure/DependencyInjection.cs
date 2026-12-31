using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Infrastructure.Persistence.Context;
using Condominio.Infrastructure.Persistence.Seeds;
using Condominio.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Condominio.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "A connection string 'DefaultConnection' não foi configurada.");
        }

        var seedEnabled = bool.TryParse(
            configuration["Database:SeedEnabled"],
            out var enabled) && enabled;

        services.AddDbContext<CondominioDbContext>(options =>
        {
            options.UseSqlServer(connectionString);

            if (seedEnabled)
            {
                options.UseSeeding((context, _) =>
                {
                    CondominioSeeder.Seed(
                        (CondominioDbContext)context);
                });

                options.UseAsyncSeeding(
                    async (context, _, cancellationToken) =>
                    {
                        await CondominioSeeder.SeedAsync(
                            (CondominioDbContext)context,
                            cancellationToken);
                    });
            }            
        });
        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<CondominioDbContext>());

        services.AddScoped<ICidadeRepository, CidadeRepository>();
        services.AddScoped<IEdificioRepository, EdificioRepository>();
        services.AddScoped<IApartamentoRepository, ApartamentoRepository>();
        services.AddScoped<IPagamentoRepository, PagamentoRepository>();
        services.AddScoped<IRankingRepository, RankingRepository>();

        return services;
    }
}