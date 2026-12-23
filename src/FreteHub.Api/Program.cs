var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FreteHub")
    ?? throw new InvalidOperationException("Connection String não encontrada");


//register services
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "postgres");


var app = builder.Build();

//health check
app.MapHealthChecks("/health");

app.Run();