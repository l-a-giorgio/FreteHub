using FreteHub.Api.Erros;
using FreteHub.Api.Observabilidade;
using FreteHub.Api.Autenticacao;
using Serilog;
using FreteHub.Api.Features.Token;
using System.Globalization;
using FluentValidation;
using FreteHub.Api.Validacao;
using FreteHub.Api.OpenApi;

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
builder.Services.AddAutenticacaoJwt(builder.Configuration);
builder.Services.AddSwagger();
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
    options.PipelineBehaviors = [typeof(ValidatorBehavior<,>)];
});

ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("pt-BR");
builder.Services.AddValidatorsFromAssemblyContaining<Program>();


var connectionString = builder.Configuration.GetConnectionString("FreteHub")
    ?? throw new InvalidOperationException("Connection string não encontrada");

builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgres");

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

//app.MapHealthChecks("/health").AllowAnonymous();
var v1 = app.NewVersionedApi().MapGroup("").HasApiVersion(1);
v1.MapEmitirToken();
v1.MapHealthChecks("/health").AllowAnonymous();
//app.MapGet("/teste/logado", (HttpContext http) => http.User.Claims.Select(c => $"{c.Type}: {c.Value}"));
//app.MapGet("/teste/operador", () => "ok").RequireAuthorization(Roles.Operador);

app.Run();