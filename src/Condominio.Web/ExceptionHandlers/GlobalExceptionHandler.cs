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

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Erro inesperado em {Method} {Path}. TraceId: {TraceId}",
                httpContext.Request.Method,
                originalPath,
                httpContext.TraceIdentifier);
        }
        else
        {
            logger.LogWarning(
                "Falha na requisição {Method} {Path}. Status: {StatusCode}. " +
                "Motivo: {Message}. TraceId: {TraceId}",
                httpContext.Request.Method,
                originalPath,
                statusCode,
                exception.Message,
                httpContext.TraceIdentifier);
        }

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