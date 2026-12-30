namespace Condominio.Domain.Entities;

public class PagamentoCondominio
{
    private const decimal ValorMaximoPagamento = 9_999_999_999_999_999.99m;
    private static readonly DateTime DataMinimaPagamento = new(1753, 1, 1);
    public int Codigo { get; private set; }
    public int CodigoApartamento { get; private set; }
    public DateTime DataPagamento { get; private set; }
    public decimal ValorPagamento { get; private set; }
    public Apartamento Apartamento { get; private set; } = null!;

    public PagamentoCondominio(int codigoApartamento, DateTime dataPagamento, decimal valorPagamento)
    {
        CodigoApartamento = ValidarCodigoApartamento(codigoApartamento);
        DataPagamento = ValidarDataPagamento(dataPagamento);
        ValorPagamento = ValidarValorPagamento(valorPagamento);
    }

    public void Atualizar(int codigoApartamento, DateTime dataPagamento, decimal valorPagamento)
    {
        var codigoApartamentoValidado = ValidarCodigoApartamento(codigoApartamento);
        var dataPagamentoValidada = ValidarDataPagamento(dataPagamento);
        var valorPagamentoValidado = ValidarValorPagamento(valorPagamento);

        CodigoApartamento = codigoApartamentoValidado;
        DataPagamento = dataPagamentoValidada;
        ValorPagamento = valorPagamentoValidado;
    }

    private static int ValidarCodigoApartamento(int codigoApartamento)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(codigoApartamento);
        return codigoApartamento;
    }

    private static DateTime ValidarDataPagamento(DateTime dataPagamento)
    {
        if (dataPagamento > DateTime.Now)
        {
            throw new ArgumentException("Data de pagamento não pode ser futura.",
                nameof(dataPagamento));
        }
        if (dataPagamento < DataMinimaPagamento)
        {
            throw new ArgumentOutOfRangeException(
                nameof(dataPagamento),
                dataPagamento,
                "Data de pagamento inválida."
                );
        }
        return dataPagamento;
    }

    private static decimal ValidarValorPagamento(decimal valorPagamento)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(valorPagamento);
        if (valorPagamento > ValorMaximoPagamento)
        {
            throw new ArgumentOutOfRangeException(
                nameof(valorPagamento),
                valorPagamento,
                "Valor do pagamento excede o limite máximo permitido."
                );
        }
        if (decimal.Round(valorPagamento, 2) != valorPagamento)
        {
            throw new ArgumentException("Valor do pagamento não pode ter mais de duas casas decimais.",
                nameof(valorPagamento));
        }
        return valorPagamento;
    }
}
