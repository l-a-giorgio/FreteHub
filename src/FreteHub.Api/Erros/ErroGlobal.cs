using FreteHub.Api.Features.Token;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using FluentValidation;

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
            ValidationException erro => new HttpValidationProblemDetails(GroupErrors(erro))
            { 
                Status = StatusCodes.Status400BadRequest,
                Title = "Requisição inválida",
                Detail = "Um ou mais campos inválidos."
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

    private static Dictionary<string, string[]> GroupErrors(ValidationException erro) =>
    erro.Errors
        .GroupBy(f => JsonNamingPolicy.CamelCase.ConvertName(f.PropertyName))
        .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(f => f.ErrorMessage).ToArray());
}