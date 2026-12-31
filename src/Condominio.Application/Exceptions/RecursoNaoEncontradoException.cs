namespace Condominio.Application.Exceptions;

public sealed class RecursoNaoEncontradoException(string mensagem)
    : Exception(mensagem);