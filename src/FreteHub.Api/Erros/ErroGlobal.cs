using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FreteHub.Api.Erros;

public sealed class ErroGlobal(
    IProblemDetailsService problemDetails,
    ILogger<ErroGlobal> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var excecao = exception switch
        {
            BadHttpRequestException erro => new ProblemDetails
            {
                Status = erro.StatusCode,
                Title = "Requisição inválida",
                Detail = "O corpo ou os parâmetros da requisição inválidos"
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Erro interno",
                Detail = "Ocorreu um erro inesperado"
            }
        };

        if (excecao.Status >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Erro não tratado");

        context.Response.StatusCode = excecao.Status!.Value;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = excecao,
            Exception = exception
        });
    }
}