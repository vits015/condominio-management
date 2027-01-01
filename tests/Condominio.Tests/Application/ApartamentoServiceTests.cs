using Condominio.Application.Exceptions;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Services;
using Condominio.Domain.Entities;
using Moq;

namespace Condominio.Tests.Application;

public class ApartamentoServiceTests
{
    private readonly Mock<IApartamentoRepository> _repositorio = new(MockBehavior.Strict);
    private readonly Mock<IEdificioRepository> _edificios = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ApartamentoService _servico;

    public ApartamentoServiceTests()
    {
        _servico = new ApartamentoService(_repositorio.Object, _edificios.Object, _unitOfWork.Object);
    }

    [Fact]
    public async Task CriarAsync_QuandoEdificioInexistente_DeveRejeitarSemSalvar()
    {
        _edificios.Setup(r => r.ObterPorCodigoAsync(3, default)).ReturnsAsync((Edificio?)null);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _servico.CriarAsync(new(3, 80m, 2, 1)));

        _repositorio.VerifyNoOtherCalls();
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public async Task CriarAsync_QuandoAndarForaDoEdificio_DeveRejeitarSemSalvar(int andar)
    {
        _edificios.Setup(r => r.ObterPorCodigoAsync(3, default)).ReturnsAsync(new Edificio("Solar", 5, 1));

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.CriarAsync(new(3, 80m, andar, 1)));

        _repositorio.VerifyNoOtherCalls();
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public async Task CriarAsync_QuandoTerreoOuUltimoAndar_DeveAdicionarESalvar(int andar)
    {
        _edificios.Setup(r => r.ObterPorCodigoAsync(3, default)).ReturnsAsync(new Edificio("Solar", 5, 1));
        _repositorio.Setup(r => r.Adicionar(It.IsAny<Apartamento>()));

        await _servico.CriarAsync(new(3, 80m, andar, 1));

        _repositorio.Verify(r => r.Adicionar(It.Is<Apartamento>(a =>
            a.CodigoEdificio == 3 && a.Andar == andar && a.Metragem == 80m && a.NumeroQuartos == 1)), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_QuandoAndarNaoExisteNoDestino_DevePreservarVinculo()
    {
        var apartamento = new Apartamento(3, 80m, 4, 1);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(apartamento);
        _edificios.Setup(r => r.ObterPorCodigoAsync(9, default)).ReturnsAsync(new Edificio("Vista", 2, 1));

        await Assert.ThrowsAsync<RegraNegocioException>(
            () => _servico.AtualizarAsync(7, new(9, 80m, 4, 1)));

        Assert.Equal(3, apartamento.CodigoEdificio);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RemoverAsync_QuandoPossuiPagamentos_DeveBloquearExclusao()
    {
        var entidade = new Apartamento(3, 80m, 2, 1);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(entidade);
        _repositorio.Setup(r => r.PossuiPagamentosAsync(7, default)).ReturnsAsync(true);

        await Assert.ThrowsAsync<RegraNegocioException>(() => _servico.RemoverAsync(7));

        _repositorio.Verify(r => r.Remover(It.IsAny<Apartamento>()), Times.Never);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RemoverAsync_QuandoSemPagamentos_DeveRemoverESalvar()
    {
        var entidade = new Apartamento(3, 80m, 2, 1);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(entidade);
        _repositorio.Setup(r => r.PossuiPagamentosAsync(7, default)).ReturnsAsync(false);
        _repositorio.Setup(r => r.Remover(entidade));

        await _servico.RemoverAsync(7);

        _repositorio.Verify(r => r.Remover(entidade), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
