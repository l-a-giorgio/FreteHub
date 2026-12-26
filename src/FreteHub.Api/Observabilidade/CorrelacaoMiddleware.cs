using Serilog.Context;

namespace FreteHub.Api.Observabilidade;

public sealed class CorrelacaoMiddleware(RequestDelegate next)
{
    public const string cabecalho = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var recebido = context.Request.Headers[cabecalho].ToString();
        var correlationId = (Guid.TryParse(recebido, out var id) ? id : Guid.NewGuid()).ToString();

        context.TraceIdentifier = correlationId;
        context.Response.Headers[cabecalho] = correlationId;

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}