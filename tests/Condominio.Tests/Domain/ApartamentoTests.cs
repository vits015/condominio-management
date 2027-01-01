using Condominio.Domain.Entities;

namespace Condominio.Tests.Domain;

public class ApartamentoTests
{
    [Fact]
    public void Criar_QuandoTerreoSemQuartos_DeveAceitarValoresZero()
    {
        var apartamento = new Apartamento(1, 0.01m, 0, 0);

        Assert.Equal(0, apartamento.Andar);
        Assert.Equal(0, apartamento.NumeroQuartos);
        Assert.Equal(0.01m, apartamento.Metragem);
    }

    [Theory]
    [InlineData(0, 80, 1, 2, "codigoEdificio")]
    [InlineData(-1, 80, 1, 2, "codigoEdificio")]
    [InlineData(1, 0, 1, 2, "metragem")]
    [InlineData(1, -1, 1, 2, "metragem")]
    [InlineData(1, 80, -1, 2, "andar")]
    [InlineData(1, 80, 1, -1, "numeroQuartos")]
    public void Criar_QuandoValorForaDoIntervalo_DeveRejeitarParametro(
        int edificio, int metragem, int andar, int quartos, string parametro)
    {
        Assert.Throws<ArgumentOutOfRangeException>(parametro,
            () => new Apartamento(edificio, metragem, andar, quartos));
    }

    [Fact]
    public void Criar_QuandoMetragemTemTresCasasDecimais_DeveRejeitarSemArredondar()
    {
        Assert.Throws<ArgumentException>("metragem", () => new Apartamento(1, 80.001m, 2, 1));
    }

    [Fact]
    public void Criar_DeveAceitarMetragemMaximaERejeitarUmCentesimoAcima()
    {
        const decimal maxima = 9_999_999_999_999_999.99m;

        var apartamento = new Apartamento(1, maxima, 2, 1);

        Assert.Equal(maxima, apartamento.Metragem);
        Assert.Throws<ArgumentOutOfRangeException>("metragem", () => new Apartamento(1, maxima + 0.01m, 2, 1));
    }

    [Fact]
    public void Atualizar_QuandoDadosValidos_DeveAplicarAlteracoes()
    {
        var apartamento = new Apartamento(1, 80m, 2, 1);

        apartamento.Atualizar(2, 95.75m, 4, 3);

        Assert.Equal(2, apartamento.CodigoEdificio);
        Assert.Equal(95.75m, apartamento.Metragem);
        Assert.Equal(4, apartamento.Andar);
        Assert.Equal(3, apartamento.NumeroQuartos);
    }

    [Fact]
    public void Atualizar_QuandoQuartosInvalidos_DevePreservarDadosAnteriores()
    {
        var apartamento = new Apartamento(1, 80m, 2, 1);

        Assert.Throws<ArgumentOutOfRangeException>("numeroQuartos", () => apartamento.Atualizar(2, 95.75m, 4, -1));

        Assert.Equal(1, apartamento.CodigoEdificio);
        Assert.Equal(80m, apartamento.Metragem);
        Assert.Equal(2, apartamento.Andar);
        Assert.Equal(1, apartamento.NumeroQuartos);
    }
}
