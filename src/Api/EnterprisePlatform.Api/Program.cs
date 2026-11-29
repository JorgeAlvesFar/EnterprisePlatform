using EnterprisePlatform.Api.DependencyInjection;
using EnterprisePlatform.Api.Middleware;
using EnterprisePlatform.Infrastructure.Configuration;
using EnterprisePlatform.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = Environment.GetEnvironmentVariable(EnvConnectionStringProvider.EnvironmentVariableName);
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddEnterprisePlatformRepositoryAdo();
}
else if (builder.Environment.IsDevelopment())
{
    // Local shell/Swagger: ORM registrado com provider stub (queries ainda são placeholders).
    builder.Services.AddEnterprisePlatformRepositoryAdoDevelopmentStub();
}
else
{
    throw new InvalidOperationException(
        $"Defina '{EnvConnectionStringProvider.EnvironmentVariableName}' (Npgsql, Pooling=true).");
}

builder.Services.AddGeneratedSolutionDependencies();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins).AllowCredentials();
        }
        else
        {
            policy.SetIsOriginAllowed(_ => false);
        }

        policy.AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseCors();
app.MapControllers();
app.Run();
