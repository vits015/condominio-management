using Condominio.Application.DTOs.Ranking;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Services;
using Moq;

namespace Condominio.Tests.Application;

public class RankingServiceTests
{
    private readonly Mock<IRankingRepository> _repositorio = new(MockBehavior.Strict);
    private readonly RankingService _servico;

    public RankingServiceTests()
    {
        _servico = new RankingService(_repositorio.Object);
    }

    [Fact]
    public async Task ObterRankingAsync_QuandoPeriodoInvertido_DeveRejeitarSemConsultar()
    {
        var inicio = new DateTime(2026, 5, 31);

        await Assert.ThrowsAsync<ArgumentException>("dataInicio",
            () => _servico.ObterRankingAsync(inicio, inicio.AddDays(-1)));

        _repositorio.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(1899, 12, 31, "dataInicio")]
    [InlineData(2079, 6, 7, "dataInicio")]
    [InlineData(1899, 12, 31, "dataTermino")]
    [InlineData(2079, 6, 7, "dataTermino")]
    public async Task ObterRankingAsync_QuandoDataForaDoLimite_DeveRejeitarParametro(
        int ano, int mes, int dia, string parametro)
    {
        var invalida = new DateTime(ano, mes, dia);
        var valida = new DateTime(2026, 1, 1);
        var inicio = parametro == "dataInicio" ? invalida : valida;
        var termino = parametro == "dataTermino" ? invalida : valida;

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(parametro,
            () => _servico.ObterRankingAsync(inicio, termino));

        _repositorio.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ObterRankingAsync_QuandoPeriodoNosLimites_DeveAceitarAmbasAsDatas()
    {
        var inicio = new DateTime(1900, 1, 1);
        var termino = new DateTime(2079, 6, 6);
        _repositorio.Setup(r => r.ObterRankingAsync(inicio, termino, default))
            .ReturnsAsync(Array.Empty<RankingCondominioDto>());

        var ranking = await _servico.ObterRankingAsync(inicio, termino);

        Assert.Empty(ranking);
        _repositorio.Verify(r => r.ObterRankingAsync(inicio, termino, default), Times.Once);
    }

    [Fact]
    public async Task ObterRankingAsync_QuandoMesmoDia_DeveIgnorarHorariosERepassarToken()
    {
        var dia = new DateTime(2026, 5, 31);
        using var cancelamento = new CancellationTokenSource();
        var token = cancelamento.Token;
        var item = new RankingCondominioDto(1, 7, 3, "Solar", 80m, 4, 2, "Salvador", "BA", 500m);
        _repositorio.Setup(r => r.ObterRankingAsync(dia, dia, token)).ReturnsAsync(new[] { item });

        var ranking = await _servico.ObterRankingAsync(dia.AddHours(18), dia.AddHours(8), token);

        Assert.Equal(item, Assert.Single(ranking));
        _repositorio.Verify(r => r.ObterRankingAsync(dia, dia, token), Times.Once);
    }
}
