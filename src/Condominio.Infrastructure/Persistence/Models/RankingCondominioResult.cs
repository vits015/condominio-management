using System.ComponentModel.DataAnnotations.Schema;

namespace Condominio.Infrastructure.Persistence.Models;

internal sealed class RankingCondominioResult
{
    [Column("CODIGO_APARTAMENTO")]
    public int CodigoApartamento { get; set; }

    [Column("CODIGO_EDIFICIO")]
    public int CodigoEdificio { get; set; }

    [Column("NOME_EDIFICIO")]
    public string NomeEdificio { get; set; } = string.Empty;

    [Column("METRAGEM")]
    public decimal Metragem { get; set; }

    [Column("ANDAR")]
    public int Andar { get; set; }

    [Column("NUMERO_QUARTOS")]
    public int NumeroQuartos { get; set; }

    [Column("NOME_CIDADE")]
    public string NomeCidade { get; set; } = string.Empty;

    [Column("ESTADO")]
    public string Estado { get; set; } = string.Empty;

    [Column("VALOR_PAGAMENTO")]
    public decimal TotalPago { get; set; }
}