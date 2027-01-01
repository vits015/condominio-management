using Condominio.Domain.Entities;

namespace Condominio.Tests.Domain;

public class CidadeTests
{
    [Fact]
    public void Criar_QuandoDadosValidos_DeveRemoverEspacosExternosEConverterUfParaMaiusculas()
    {
        var cidade = new Cidade("  Feira de Santana  ", " ba ");

        Assert.Equal("Feira de Santana", cidade.Nome);
        Assert.Equal("BA", cidade.Estado);
    }

    [Fact]
    public void Criar_QuandoNomeTem50CaracteresAposRemoverEspacos_DeveAceitarNome()
    {
        var nome = new string('A', 50);

        var cidade = new Cidade($" {nome} ", "BA");

        Assert.Equal(nome, cidade.Nome);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_QuandoNomeAusente_DeveRejeitarNome(string? nome)
    {
        Assert.Throws<ArgumentException>("nome", () => new Cidade(nome!, "BA"));
    }

    [Fact]
    public void Criar_QuandoNomeExcede50Caracteres_DeveRejeitarNome()
    {
        var nome = new string('A', 51);

        Assert.Throws<ArgumentException>("nome", () => new Cidade(nome, "BA"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("B")]
    [InlineData("BAA")]
    [InlineData("B1")]
    [InlineData("ÁB")]
    public void Criar_QuandoUfInvalida_DeveRejeitarEstado(string? estado)
    {
        Assert.Throws<ArgumentException>("estado", () => new Cidade("Salvador", estado!));
    }
}
