using Condominio.Application.Exceptions;
using Condominio.Application.Interfaces;
using Condominio.Application.Interfaces.Repositories;
using Condominio.Application.Services;
using Condominio.Domain.Entities;
using Moq;

namespace Condominio.Tests.Application;

public class PagamentoServiceTests
{
    private readonly Mock<IPagamentoRepository> _repositorio = new(MockBehavior.Strict);
    private readonly Mock<IApartamentoRepository> _apartamentos = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly PagamentoService _servico;

    public PagamentoServiceTests()
    {
        _servico = new PagamentoService(_repositorio.Object, _apartamentos.Object, _unitOfWork.Object);
    }

    private static readonly DateTime Data = new(2020, 5, 10);

    [Fact]
    public async Task CriarAsync_QuandoApartamentoInexistente_DeveRejeitarSemSalvar()
    {
        _apartamentos.Setup(r => r.ExisteAsync(3, default)).ReturnsAsync(false);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _servico.CriarAsync(new(3, Data, 450m)));

        _repositorio.VerifyNoOtherCalls();
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CriarAsync_QuandoValido_DeveAdicionarPagamentoESalvar()
    {
        _apartamentos.Setup(r => r.ExisteAsync(3, default)).ReturnsAsync(true);
        _repositorio.Setup(r => r.Adicionar(It.IsAny<PagamentoCondominio>()));

        await _servico.CriarAsync(new(3, Data, 450.25m));

        _repositorio.Verify(r => r.Adicionar(It.Is<PagamentoCondominio>(p =>
            p.CodigoApartamento == 3 && p.DataPagamento == Data && p.ValorPagamento == 450.25m)), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task AtualizarAsync_QuandoDestinoInexistente_DevePreservarPagamento()
    {
        var pagamento = new PagamentoCondominio(3, Data, 450m);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(pagamento);
        _apartamentos.Setup(r => r.ExisteAsync(9, default)).ReturnsAsync(false);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _servico.AtualizarAsync(7, new(9, Data, 500m)));

        Assert.Equal(3, pagamento.CodigoApartamento);
        Assert.Equal(450m, pagamento.ValorPagamento);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task AtualizarAsync_QuandoValido_DeveAlterarDataEValorESalvar()
    {
        var pagamento = new PagamentoCondominio(3, Data, 450m);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(pagamento);

        await _servico.AtualizarAsync(7, new(3, Data.AddDays(1), 500.75m));

        Assert.Equal(Data.AddDays(1), pagamento.DataPagamento);
        Assert.Equal(500.75m, pagamento.ValorPagamento);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task RemoverAsync_QuandoPagamentoInexistente_DeveRejeitarSemSalvar()
    {
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync((PagamentoCondominio?)null);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => _servico.RemoverAsync(7));

        _repositorio.Verify(r => r.Remover(It.IsAny<PagamentoCondominio>()), Times.Never);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RemoverAsync_QuandoPagamentoExiste_DeveRemoverESalvar()
    {
        var pagamento = new PagamentoCondominio(3, Data, 450m);
        _repositorio.Setup(r => r.ObterPorCodigoAsync(7, default)).ReturnsAsync(pagamento);
        _repositorio.Setup(r => r.Remover(pagamento));

        await _servico.RemoverAsync(7);

        _repositorio.Verify(r => r.Remover(pagamento), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
