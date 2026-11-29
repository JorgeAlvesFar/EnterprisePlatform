using EnterprisePlatform.Api.DependencyInjection;
using EnterprisePlatform.Api.Middleware;
using EnterprisePlatform.Api.Security;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using EnterprisePlatform.Infrastructure.Bootstrap;
using EnterprisePlatform.Infrastructure.Configuration;
using EnterprisePlatform.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;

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
    // Local: ORM com stub + usuários em memória para validar login sem Neon.
    builder.Services.AddEnterprisePlatformRepositoryAdoDevelopmentStub();
}
else
{
    throw new InvalidOperationException(
        $"Defina '{EnvConnectionStringProvider.EnvironmentVariableName}' (Npgsql, Pooling=true).");
}

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddSingleton<JwtAuthTokenIssuer>();
builder.Services.AddSingleton<IAuthTokenIssuer>(sp => sp.GetRequiredService<JwtAuthTokenIssuer>());
builder.Services.AddHostedService<FoundationBootstrapHostedService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<JwtAuthTokenIssuer>((options, issuer) =>
    {
        options.TokenValidationParameters = issuer.CreateValidationParameters();
        options.MapInboundClaims = false;
    });
builder.Services.AddAuthorization();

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
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
