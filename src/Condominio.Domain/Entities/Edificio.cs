namespace Condominio.Domain.Entities;

public class Edificio
{
    private readonly List<Apartamento> _apartamentos = [];

    public int Codigo { get; private set; }
    public string Nome { get; private set; }
    public int Andares { get; private set; }
    public int CodigoCidade { get; private set; }
    public Cidade Cidade { get; private set; } = null!;
    public IReadOnlyCollection<Apartamento> Apartamentos => _apartamentos.AsReadOnly();

    public Edificio(string nome, int andares, int codigoCidade)
    {
        Nome = ValidarNome(nome);
        Andares = ValidarAndares(andares);
        CodigoCidade = ValidarCodigoCidade(codigoCidade);
    }

    public void Atualizar(string nome, int andares, int codigoCidade)
    {
        var nomeValidado = ValidarNome(nome);
        var andaresValidados = ValidarAndares(andares);
        var codigoCidadeValidado = ValidarCodigoCidade(codigoCidade);

        Nome = nomeValidado;
        Andares = andaresValidados;
        CodigoCidade = codigoCidadeValidado;
    }

    public bool PossuiAndar(int andar) => andar >= 0 && andar <= Andares;

    private static string ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome do edifício não pode ser nulo ou vazio.",
                nameof(nome));
        }
        nome = nome.Trim();
        if (nome.Length > 50)
        {
            throw new ArgumentException("Nome do edifício não pode ter mais de 50 caracteres.",
                nameof(nome));
        }
        return nome;
    }

    private static int ValidarAndares(int andares)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(andares);
        return andares;
    }

    private static int ValidarCodigoCidade(int codigoCidade)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(codigoCidade);
        return codigoCidade;
    }
}
