using Condominio.Domain.Entities;

namespace Condominio.Tests.Domain;

public class PagamentoCondominioTests
{
    private static readonly DateTime DataValida = new(2020, 5, 10, 14, 30, 0);

    [Fact]
    public void Criar_QuandoDataMinimaEUmCentavo_DeveAceitarPagamento()
    {
        var dataMinima = new DateTime(1900, 1, 1);

        var pagamento = new PagamentoCondominio(1, dataMinima, 0.01m);

        Assert.Equal(dataMinima, pagamento.DataPagamento);
        Assert.Equal(0.01m, pagamento.ValorPagamento);
    }

    [Fact]
    public void Criar_QuandoDataAnteriorAoMinimo_DeveRejeitarData()
    {
        var data = new DateTime(1899, 12, 31, 23, 59, 59);

        Assert.Throws<ArgumentOutOfRangeException>("dataPagamento", () => new PagamentoCondominio(1, data, 100m));
    }

    [Fact]
    public void Criar_QuandoDataFutura_DeveRejeitarData()
    {
        var amanha = DateTime.Today.AddDays(1);

        Assert.Throws<ArgumentException>("dataPagamento", () => new PagamentoCondominio(1, amanha, 100m));
    }

    [Theory]
    [InlineData(0, 100, "codigoApartamento")]
    [InlineData(-1, 100, "codigoApartamento")]
    [InlineData(1, 0, "valorPagamento")]
    [InlineData(1, -1, "valorPagamento")]
    public void Criar_QuandoValorForaDoIntervalo_DeveRejeitarParametro(int apartamento, int valor, string parametro)
    {
        Assert.Throws<ArgumentOutOfRangeException>(parametro,
            () => new PagamentoCondominio(apartamento, DataValida, valor));
    }

    [Fact]
    public void Criar_DeveAceitarValorMaximoERejeitarUmCentavoAcima()
    {
        const decimal maximo = 9_999_999_999_999_999.99m;

        var pagamento = new PagamentoCondominio(1, DataValida, maximo);

        Assert.Equal(maximo, pagamento.ValorPagamento);
        Assert.Throws<ArgumentOutOfRangeException>("valorPagamento",
            () => new PagamentoCondominio(1, DataValida, maximo + 0.01m));
    }

    [Fact]
    public void Criar_QuandoValorTemTresCasasDecimais_DeveRejeitarSemArredondar()
    {
        Assert.Throws<ArgumentException>("valorPagamento", () => new PagamentoCondominio(1, DataValida, 100.001m));
    }

    [Fact]
    public void Atualizar_QuandoDadosValidos_DeveAplicarAlteracoes()
    {
        var pagamento = new PagamentoCondominio(1, DataValida, 100m);
        var novaData = DataValida.AddDays(1);

        pagamento.Atualizar(2, novaData, 205.75m);

        Assert.Equal(2, pagamento.CodigoApartamento);
        Assert.Equal(novaData, pagamento.DataPagamento);
        Assert.Equal(205.75m, pagamento.ValorPagamento);
    }

    [Fact]
    public void Atualizar_QuandoDataAnteriorAoMinimo_DevePreservarDadosAnteriores()
    {
        var pagamento = new PagamentoCondominio(1, DataValida, 100m);
        var dataInvalida = new DateTime(1900, 1, 1).AddTicks(-1);

        Assert.Throws<ArgumentOutOfRangeException>("dataPagamento",
            () => pagamento.Atualizar(2, dataInvalida, 205.75m));

        Assert.Equal(1, pagamento.CodigoApartamento);
        Assert.Equal(DataValida, pagamento.DataPagamento);
        Assert.Equal(100m, pagamento.ValorPagamento);
    }

    [Fact]
    public void Atualizar_QuandoValorInvalido_DevePreservarDadosAnteriores()
    {
        var pagamento = new PagamentoCondominio(1, DataValida, 100m);

        Assert.Throws<ArgumentException>("valorPagamento",
            () => pagamento.Atualizar(2, DataValida.AddDays(1), 205.751m));

        Assert.Equal(1, pagamento.CodigoApartamento);
        Assert.Equal(DataValida, pagamento.DataPagamento);
        Assert.Equal(100m, pagamento.ValorPagamento);
    }
}
