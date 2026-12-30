using Condominio.Domain.Entities;
using Condominio.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Condominio.Infrastructure.Persistence.Seeds;

public static class CondominioSeeder
{
    public static void Seed(CondominioDbContext context)
    {
        if (context.Cidades.Any())
            return;

        using var transaction = context.Database.CurrentTransaction is null
            ? context.Database.BeginTransaction()
            : null;

        var cidades = CriarCidades();

        context.Cidades.AddRange(cidades);
        context.SaveChanges();

        var edificios = CriarEdificios(cidades);

        context.Edificios.AddRange(edificios);
        context.SaveChanges();

        var apartamentos = CriarApartamentos(edificios);

        context.Apartamentos.AddRange(apartamentos);
        context.SaveChanges();

        var pagamentos = CriarPagamentos(apartamentos);

        context.PagamentosCondominio.AddRange(pagamentos);
        context.SaveChanges();

        transaction?.Commit();
    }

    public static async Task SeedAsync(
        CondominioDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (await context.Cidades.AnyAsync(cancellationToken))
            return;

        await using var transaction = context.Database.CurrentTransaction is null
            ? await context.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var cidades = CriarCidades();

        context.Cidades.AddRange(cidades);
        await context.SaveChangesAsync(cancellationToken);

        var edificios = CriarEdificios(cidades);

        context.Edificios.AddRange(edificios);
        await context.SaveChangesAsync(cancellationToken);

        var apartamentos = CriarApartamentos(edificios);

        context.Apartamentos.AddRange(apartamentos);
        await context.SaveChangesAsync(cancellationToken);

        var pagamentos = CriarPagamentos(apartamentos);

        context.PagamentosCondominio.AddRange(pagamentos);
        await context.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
    }

    private static List<Cidade> CriarCidades()
    {
        return
        [
            new Cidade("São Paulo", "SP"),
            new Cidade("Campinas", "SP"),
            new Cidade("Salvador", "BA"),
            new Cidade("Belo Horizonte", "MG"),
            new Cidade("Rio de Janeiro", "RJ")
        ];
    }

    private static List<Edificio> CriarEdificios(
        IReadOnlyCollection<Cidade> cidades)
    {
        var saoPaulo = cidades.Single(c =>
            c.Nome == "São Paulo" && c.Estado == "SP");

        var campinas = cidades.Single(c =>
            c.Nome == "Campinas" && c.Estado == "SP");

        var salvador = cidades.Single(c =>
            c.Nome == "Salvador" && c.Estado == "BA");

        var beloHorizonte = cidades.Single(c =>
            c.Nome == "Belo Horizonte" && c.Estado == "MG");

        var rioDeJaneiro = cidades.Single(c =>
            c.Nome == "Rio de Janeiro" && c.Estado == "RJ");

        return
        [
            new Edificio("Edifício Atlântico", 15, salvador.Codigo),
            new Edificio("Edifício Paulista", 20, saoPaulo.Codigo),
            new Edificio("Edifício Horizonte", 12, beloHorizonte.Codigo),
            new Edificio("Edifício Imperial", 10, campinas.Codigo),
            new Edificio("Edifício Copacabana", 18, rioDeJaneiro.Codigo)
        ];
    }

    private static List<Apartamento> CriarApartamentos(
        IReadOnlyCollection<Edificio> edificios)
    {
        var atlantico = edificios.Single(e =>
            e.Nome == "Edifício Atlântico");

        var paulista = edificios.Single(e =>
            e.Nome == "Edifício Paulista");

        var horizonte = edificios.Single(e =>
            e.Nome == "Edifício Horizonte");

        var imperial = edificios.Single(e =>
            e.Nome == "Edifício Imperial");

        var copacabana = edificios.Single(e =>
            e.Nome == "Edifício Copacabana");

        return
        [
            // Edifício Atlântico
            new Apartamento(atlantico.Codigo, 85.50m, 2, 2),
            new Apartamento(atlantico.Codigo, 120.00m, 5, 3),
            new Apartamento(atlantico.Codigo, 180.75m, 15, 4),

            // Edifício Paulista
            new Apartamento(paulista.Codigo, 65.00m, 3, 1),
            new Apartamento(paulista.Codigo, 110.50m, 10, 3),
            new Apartamento(paulista.Codigo, 250.00m, 20, 5),

            // Edifício Horizonte
            new Apartamento(horizonte.Codigo, 75.00m, 1, 2),
            new Apartamento(horizonte.Codigo, 98.90m, 6, 3),
            new Apartamento(horizonte.Codigo, 145.00m, 12, 4),

            // Edifício Imperial
            new Apartamento(imperial.Codigo, 55.00m, 0, 1),
            new Apartamento(imperial.Codigo, 90.00m, 4, 2),
            new Apartamento(imperial.Codigo, 135.50m, 10, 3),

            // Edifício Copacabana
            new Apartamento(copacabana.Codigo, 45.00m, 2, 0),
            new Apartamento(copacabana.Codigo, 160.00m, 8, 3),
            new Apartamento(copacabana.Codigo, 300.00m, 18, 5)
        ];
    }

    private static List<PagamentoCondominio> CriarPagamentos(
        IReadOnlyList<Apartamento> apartamentos)
    {
        var pagamentos = new List<PagamentoCondominio>();

        // Posição do apartamento na lista e valor mensal.
        (int Indice, decimal ValorMensal)[] valores =
        [
            (0, 450.00m),
            (1, 650.00m),
            (2, 1200.00m),

            (3, 400.00m),
            (4, 850.00m),
            (5, 1800.00m),

            (6, 350.00m),
            (7, 550.00m),
            (8, 950.00m),

            (10, 500.00m),

            (13, 1200.00m),
            (14, 2500.00m)
        ];

        foreach (var (indice, valorMensal) in valores)
        {
            var apartamento = apartamentos[indice];

            for (var mes = 1; mes <= 5; mes++)
            {
                var dataPagamento = mes == 5
                    ? new DateTime(2026, 5, 31, 18, 30, 0)
                    : new DateTime(2026, mes, 10, 10, 0, 0);

                var pagamento = new PagamentoCondominio(
                    apartamento.Codigo,
                    dataPagamento,
                    valorMensal);

                pagamentos.Add(pagamento);
            }
        }

        return pagamentos;
    }
}