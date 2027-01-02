using Condominio.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Condominio.Web.ExceptionHandlers;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var originalPath = httpContext.Features
            .Get<IExceptionHandlerPathFeature>()?.Path
            ?? httpContext.Request.Path.Value;

        if (!new PathString(originalPath).StartsWithSegments("/api"))
            return false;

        var (statusCode, titulo, detalhe) = exception switch
        {
            RecursoNaoEncontradoException ex => (
                StatusCodes.Status404NotFound,
                "Recurso não encontrado",
                ex.Message),

            RegraNegocioException ex => (
                StatusCodes.Status422UnprocessableEntity,
                "Regra de negócio violada",
                ex.Message),

            ArgumentException => (
                StatusCodes.Status400BadRequest,
                "Dados inválidos",
                "Verifique os dados informados."),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno do servidor",
                "Ocorreu um erro inesperado. Tente novamente.")
        };

        Exception? diagnostico = null;
#if DEBUG
        if (httpContext.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment())
            diagnostico = exception;
#endif

        var nivel = statusCode == StatusCodes.Status500InternalServerError
            ? LogLevel.Error
            : LogLevel.Warning;

        logger.Log(nivel, diagnostico,
            "Falha na requisição {Method} {Path}. Status: {StatusCode}. TraceId: {TraceId}",
            httpContext.Request.Method,
            originalPath,
            statusCode,
            httpContext.TraceIdentifier);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = titulo,
            Detail = detalhe,
            Instance = originalPath
        };

        problemDetails.Extensions["traceId"] =
            httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            options: (System.Text.Json.JsonSerializerOptions?)null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}
