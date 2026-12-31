namespace Condominio.Application.Exceptions;

public sealed class RegraNegocioException(string mensagem)
    : Exception(mensagem);