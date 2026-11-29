using EnterprisePlatform.Application.Abstractions;
using EnterprisePlatform.Application.DependencyInjection;
using EnterprisePlatform.Infrastructure.DependencyInjection;
using EnterprisePlatform.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddApplication();

// Connection string: somente variável de ambiente ENTERPRISEPLATFORM_CONNECTION_STRING
// (formato Npgsql, Pooling=true). Nunca appsettings / segredos no repositório.
var connectionString = Environment.GetEnvironmentVariable(EnvConnectionStringProvider.EnvironmentVariableName);
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddInfrastructure();
}
else if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSingleton<IOrganizationReadStore, NullOrganizationReadStore>();
}
else
{
    throw new InvalidOperationException(
        $"Defina '{EnvConnectionStringProvider.EnvironmentVariableName}' (Npgsql, Pooling=true). " +
        "Connection strings não devem ser commitadas em appsettings.");
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
