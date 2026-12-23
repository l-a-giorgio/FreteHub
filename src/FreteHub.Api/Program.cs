var builder = WebApplication.CreateBuilder(args);

//register services
builder.Services.AddHealthChecks();

var app = builder.Build();

//Primeiro teste -> health check
app.MapHealthChecks("/health");

app.Run();