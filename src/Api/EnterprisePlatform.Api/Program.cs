using EnterprisePlatform.Application.Abstractions;
using EnterprisePlatform.Application.Abstractions.AccessControl;
using EnterprisePlatform.Application.Abstractions.Audit;
using EnterprisePlatform.Application.Abstractions.Cryptography;
using EnterprisePlatform.Application.Abstractions.Identity;
using EnterprisePlatform.Application.Abstractions.Media;
using EnterprisePlatform.Application.Abstractions.Messaging;
using EnterprisePlatform.Application.Abstractions.Organization;
using EnterprisePlatform.Application.Abstractions.Realtime;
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
    builder.Services.AddSingleton<IUserReadStore, NullUserReadStore>();
    builder.Services.AddSingleton<IOrganizationReadStore, NullOrganizationReadStore>();
    builder.Services.AddSingleton<IDepartmentReadStore, NullDepartmentReadStore>();
    builder.Services.AddSingleton<ITeamReadStore, NullTeamReadStore>();
    builder.Services.AddSingleton<IRoleReadStore, NullRoleReadStore>();
    builder.Services.AddSingleton<IAccessPolicyReadStore, NullAccessPolicyReadStore>();
    builder.Services.AddSingleton<IConversationReadStore, NullConversationReadStore>();
    builder.Services.AddSingleton<IMessageReadStore, NullMessageReadStore>();
    builder.Services.AddSingleton<IPresenceReadStore, NullPresenceReadStore>();
    builder.Services.AddSingleton<IMediaAssetReadStore, NullMediaAssetReadStore>();
    builder.Services.AddSingleton<IKeyMaterialReadStore, NullKeyMaterialReadStore>();
    builder.Services.AddSingleton<IAuditEventReadStore, NullAuditEventReadStore>();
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
