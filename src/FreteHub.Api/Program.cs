using FreteHub.Api.Observabilidade;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog(logger => logger.ReadFrom.Configuration(builder.Configuration));

var connectionString = builder.Configuration.GetConnectionString("FreteHub")
    ?? throw new InvalidOperationException("A connection string 'FreteHub' não foi configurada.");

builder.Services
    .AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgres");

var app = builder.Build();

app.UseMiddleware<CorrelacaoMiddleware>();
app.UseSerilogRequestLogging();

app.MapHealthChecks("/health");

app.Run();