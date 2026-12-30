namespace Condominio.Domain.Entities;

public class Cidade
{
    private readonly List<Edificio> _edificios = [];

    public int Codigo { get; private set; }
    public string Nome { get; private set; }
    public string Estado { get; private set; }
    public IReadOnlyCollection<Edificio> Edificios => _edificios.AsReadOnly();


    public Cidade(string nome, string estado)
    {
        Nome = ValidarNome(nome);
        Estado = ValidarEstado(estado);
    }

    private static string ValidarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome da cidade não pode ser nulo ou vazio.",
                nameof(nome));
        }
        nome = nome.Trim();
        if (nome.Length > 50)
        {
            throw new ArgumentException("Nome da cidade não pode ter mais de 50 caracteres.",
                nameof(nome));
        }
        return nome;
    }

    private static string ValidarEstado(string estado)
    {
        if (string.IsNullOrWhiteSpace(estado))
        {
            throw new ArgumentException("Estado da cidade não pode ser nulo ou vazio.",
                nameof(estado));
        }
        estado = estado.Trim();
        if (estado.Length != 2 || !estado.All(char.IsAsciiLetter))
        {
            throw new ArgumentException("Estado da cidade deve ter exatamente duas letras.",
                nameof(estado));
        }
        return estado.ToUpperInvariant();
    }
}
