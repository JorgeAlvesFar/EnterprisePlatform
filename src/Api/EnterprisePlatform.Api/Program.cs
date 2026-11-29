using EnterprisePlatform.Application.Abstractions;
using EnterprisePlatform.Application.DependencyInjection;
using EnterprisePlatform.Infrastructure.DependencyInjection;
using EnterprisePlatform.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApplication();

// Origins: env ENTERPRISEPLATFORM_CORS_ORIGINS (comma-separated) or Cors:AllowedOrigins.
var allowedOrigins = Environment.GetEnvironmentVariable("ENTERPRISEPLATFORM_CORS_ORIGINS")
        ?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? [];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(allowedOrigins!)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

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

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
