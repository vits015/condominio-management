namespace Condominio.Domain.Entities;

public class Apartamento
{
    private const decimal MetragemMaxima = 9_999_999_999_999_999.99m;
    private readonly List<PagamentoCondominio> _pagamentos = [];

    public int Codigo { get; private set; }
    public int CodigoEdificio { get; private set; }
    public decimal Metragem { get; private set; }
    public int Andar { get; private set; }
    public int NumeroQuartos { get; private set; }
    public Edificio Edificio { get; private set; } = null!;
    public IReadOnlyCollection<PagamentoCondominio> Pagamentos => _pagamentos.AsReadOnly();    

    public Apartamento(int codigoEdificio, decimal metragem, int andar, int numeroQuartos)
    {
        CodigoEdificio = ValidarCodigoEdificio(codigoEdificio);
        Metragem = ValidarMetragem(metragem);
        Andar = ValidarAndar(andar);
        NumeroQuartos = ValidarNumeroQuartos(numeroQuartos);
    }

    public void Atualizar(int codigoEdificio, decimal metragem, int andar, int numeroQuartos)
    {
        var codigoEdificioValidado = ValidarCodigoEdificio(codigoEdificio);
        var metragemValidada = ValidarMetragem(metragem);
        var andarValidado = ValidarAndar(andar);
        var numeroQuartosValidado = ValidarNumeroQuartos(numeroQuartos);

        CodigoEdificio = codigoEdificioValidado;
        Metragem = metragemValidada;
        Andar = andarValidado;
        NumeroQuartos = numeroQuartosValidado;
    }

    private static int ValidarCodigoEdificio(int codigoEdificio)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(codigoEdificio);
        return codigoEdificio;
    }

    private static decimal ValidarMetragem(decimal metragem)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(metragem);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(metragem, MetragemMaxima);

        if (decimal.Round(metragem, 2) != metragem)
        {
            throw new ArgumentException("Metragem do apartamento não pode ter mais de duas casas decimais.",
                nameof(metragem));
        }
        return metragem;
    }

    private static int ValidarAndar(int andar)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(andar);
        return andar;
    }

    private static int ValidarNumeroQuartos(int numeroQuartos)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(numeroQuartos);
        return numeroQuartos;
    }
}
