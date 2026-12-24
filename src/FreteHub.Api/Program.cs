using FreteHub.Api.Erros;
using FreteHub.Api.Observabilidade;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger => logger.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = contexto =>
    {
        contexto.ProblemDetails.Instance = contexto.HttpContext.Request.Path;
        contexto.ProblemDetails.Extensions.Remove("traceId");
        contexto.ProblemDetails.Extensions["correlationId"] = contexto.HttpContext.TraceIdentifier;
    });
builder.Services.AddExceptionHandler<ErroGlobal>();
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = true);

var connectionString = builder.Configuration.GetConnectionString("FreteHub")
    ?? throw new InvalidOperationException("Connection string não encontrada ");

builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgres");

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapHealthChecks("/health");

app.Run();