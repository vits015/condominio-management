using Condominio.Application.Exceptions;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Services;
using Condominio.Domain.Entities;
using Moq;

namespace Condominio.Tests.Application;

public class EdificioServiceTests
{
    private readonly Mock<IEdificioRepository> _repositorio = new(MockBehavior.Strict);
    private readonly Mock<ICidadeRepository> _cidades = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly EdificioService _servico;

    public EdificioServiceTests()
    {
        _servico = new EdificioService(_repositorio.Object, _cidades.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task CriarAsync_QuandoCidadeInexistente_DeveRejeitarSemSalvar()
    {
        _cidades.Setup(r => r.ExisteAsync(3, default)).ReturnsAsync(false);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _servico.CriarAsync(new("Solar", 8, 3)));

        _repositorio.VerifyNoOtherCalls();
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AtualizarAsync_QuandoReducaoAtingeApartamento_DevePreservarEdificio()
    {
        var edificio = new Edificio("Solar", 8, 3);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(edificio);
        _repositorio.Setup(r => r.ObterMaiorAndarOcupadoAsync(7, default)).ReturnsAsync(6);

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(7, new("Vista", 5, 3)));

        Assert.Equal(8, edificio.Andares);
        Assert.Equal("Solar", edificio.Nome);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(6)]
    public async Task AtualizarAsync_QuandoReducaoRespeitaMaiorAndarOcupado_DeveSalvar(int? maiorAndar)
    {
        var edificio = new Edificio("Solar", 8, 3);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(edificio);
        _repositorio.Setup(r => r.ObterMaiorAndarOcupadoAsync(7, default)).ReturnsAsync(maiorAndar);

        await _servico.AtualizarAsync(7, new("Solar", 6, 3));

        Assert.Equal(6, edificio.Andares);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task RemoverAsync_QuandoPossuiApartamentos_DeveBloquearExclusao()
    {
        var entidade = new Edificio("Solar", 8, 3);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(entidade);
        _repositorio.Setup(r => r.PossuiApartamentosAsync(7, default)).ReturnsAsync(true);

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.RemoverAsync(7));

        _repositorio.Verify(r => r.Remover(It.IsAny<Edificio>()), Times.Never);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RemoverAsync_QuandoSemApartamentos_DeveRemoverESalvar()
    {
        var entidade = new Edificio("Solar", 8, 3);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(entidade);
        _repositorio.Setup(r => r.PossuiApartamentosAsync(7, default)).ReturnsAsync(false);
        _repositorio.Setup(r => r.Remover(entidade));

        await _servico.RemoverAsync(7);

        _repositorio.Verify(r => r.Remover(entidade), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
