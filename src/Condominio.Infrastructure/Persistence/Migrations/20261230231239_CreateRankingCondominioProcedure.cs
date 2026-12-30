using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Condominio.Infrastructure.Persistence.Migrations;

public partial class CreateRankingCondominioProcedure : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        const string resourceName = "Sql.sp_ranking_condominio.v1.sql";

        var assembly = typeof(CreateRankingCondominioProcedure).Assembly;

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                $"Recurso SQL não encontrado: {resourceName}");

        using var reader = new StreamReader(stream);

        var sql = reader.ReadToEnd();

        migrationBuilder.Sql($"EXEC(N'{sql.Replace("'", "''")}')");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "DROP PROCEDURE IF EXISTS dbo.sp_ranking_condominio;");
    }
}