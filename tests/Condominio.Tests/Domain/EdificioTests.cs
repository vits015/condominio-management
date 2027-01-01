using Condominio.Domain.Entities;

namespace Condominio.Tests.Domain;

public class EdificioTests
{
    [Fact]
    public void Criar_QuandoNomeTem50CaracteresAposRemoverEspacos_DeveAceitarNome()
    {
        var nome = new string('A', 50);

        var edificio = new Edificio($" {nome} ", 1, 1);

        Assert.Equal(nome, edificio.Nome);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_QuandoNomeAusente_DeveRejeitarNome(string? nome)
    {
        Assert.Throws<ArgumentException>("nome", () => new Edificio(nome!, 5, 1));
    }

    [Fact]
    public void Criar_QuandoNomeExcede50Caracteres_DeveRejeitarNome()
    {
        var nome = new string('A', 51);

        Assert.Throws<ArgumentException>("nome", () => new Edificio(nome, 5, 1));
    }

    [Theory]
    [InlineData(0, 1, "andares")]
    [InlineData(-1, 1, "andares")]
    [InlineData(5, 0, "codigoCidade")]
    [InlineData(5, -1, "codigoCidade")]
    public void Criar_QuandoNumeroInvalido_DeveRejeitarParametro(int andares, int cidade, string parametro)
    {
        Assert.Throws<ArgumentOutOfRangeException>(parametro, () => new Edificio("Solar", andares, cidade));
    }

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, true)]
    [InlineData(3, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    public void PossuiAndar_DeveIncluirDoTerreoAoUltimoAndar(int andar, bool esperado)
    {
        var edificio = new Edificio("Solar", 5, 1);

        Assert.Equal(esperado, edificio.PossuiAndar(andar));
    }

    [Fact]
    public void Atualizar_QuandoDadosValidos_DeveAplicarAlteracoes()
    {
        var edificio = new Edificio("Solar", 5, 1);

        edificio.Atualizar("  Atlântico  ", 8, 2);

        Assert.Equal("Atlântico", edificio.Nome);
        Assert.Equal(8, edificio.Andares);
        Assert.Equal(2, edificio.CodigoCidade);
    }

    [Fact]
    public void Atualizar_QuandoCidadeInvalida_DevePreservarDadosAnteriores()
    {
        var edificio = new Edificio("Solar", 5, 1);

        Assert.Throws<ArgumentOutOfRangeException>("codigoCidade", () => edificio.Atualizar("Atlântico", 8, 0));

        Assert.Equal("Solar", edificio.Nome);
        Assert.Equal(5, edificio.Andares);
        Assert.Equal(1, edificio.CodigoCidade);
    }
}
