using FreteHub.Api.Token;
using FreteHub.Api.Token.EmitirToken;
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
                Detail = "Corpo e/ou parâmetros da requisição inválido(s)"
            },
            CredenciaisInvalidasException erro => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Erro de autenticação - Não permitido",
                Detail = erro.Message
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