using System.Collections.Concurrent;
using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Domain.Entities;
using EnterprisePlatform.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Repository.ADO.Interfaces;

namespace EnterprisePlatform.Infrastructure.Repositories;

/// <summary>Persistência de usuários. Sem Commit/Rollback — UoW na API.</summary>
public class UserRepository : IUserRepository
{
    private static readonly ConcurrentDictionary<string, User> DevUsersByEmail = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<long, User> DevUsersById = new();
    private static long _devIdSeq;

    private readonly IRepositoryQuery _repositoryQuery;
    private readonly IConnectionStringProvider _connectionStringProvider;
    private readonly ILogger<UserRepository> _logger;
    private readonly string _connection = ConnectionConfigNames.Default;
    private readonly bool _useMemory;

    public UserRepository(
        IRepositoryQuery repositoryQuery,
        IConnectionStringProvider connectionStringProvider,
        ILogger<UserRepository> logger)
    {
        _repositoryQuery = repositoryQuery;
        _connectionStringProvider = connectionStringProvider;
        _logger = logger;
        _useMemory = connectionStringProvider is DevelopmentStubConnectionStringProvider;
    }

    public User? GetById(long id)
    {
        if (_useMemory)
            return DevUsersById.TryGetValue(id, out var user) ? Clone(user) : null;

        const string sql = """
            SELECT "UserId", "OrganizationId", "DisplayName", "Email", "PasswordHash", "JobTitle", "Status",
                   "CreatedAt", "CreatedUserId", "UpdatedAt", "UpdatedUserId", "DeletedAt"
            FROM public."Users"
            WHERE "UserId" = @Id AND "DeletedAt" IS NULL
            """;

        return _repositoryQuery.Read<User>(_connection)
            .Query(sql)
            .Parameter("Id", id)
            .Single();
    }

    public User? GetByEmail(string email)
    {
        if (_useMemory)
            return DevUsersByEmail.TryGetValue(email, out var user) ? Clone(user) : null;

        const string sql = """
            SELECT "UserId", "OrganizationId", "DisplayName", "Email", "PasswordHash", "JobTitle", "Status",
                   "CreatedAt", "CreatedUserId", "UpdatedAt", "UpdatedUserId", "DeletedAt"
            FROM public."Users"
            WHERE lower("Email") = lower(@Email) AND "DeletedAt" IS NULL
            """;

        return _repositoryQuery.Read<User>(_connection)
            .Query(sql)
            .Parameter("Email", email)
            .Single();
    }

    public void EnsureFoundationSchema()
    {
        if (_useMemory)
        {
            _logger.LogInformation("[User.EnsureFoundationSchema] modo memória (Development sem env).");
            return;
        }

        const string sql = """
            CREATE TABLE IF NOT EXISTS public."Organizations" (
                "OrganizationId" BIGSERIAL PRIMARY KEY,
                "Name" TEXT NOT NULL,
                "Status" TEXT NOT NULL DEFAULT 'active',
                "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
                "CreatedUserId" BIGINT NULL,
                "UpdatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
                "UpdatedUserId" BIGINT NULL,
                "DeletedAt" TIMESTAMPTZ NULL
            );

            CREATE TABLE IF NOT EXISTS public."Users" (
                "UserId" BIGSERIAL PRIMARY KEY,
                "OrganizationId" BIGINT NULL REFERENCES public."Organizations"("OrganizationId"),
                "DisplayName" TEXT NOT NULL,
                "Email" TEXT NOT NULL,
                "PasswordHash" TEXT NOT NULL,
                "JobTitle" TEXT NOT NULL DEFAULT '',
                "Status" TEXT NOT NULL DEFAULT 'active',
                "CreatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
                "CreatedUserId" BIGINT NULL,
                "UpdatedAt" TIMESTAMPTZ NOT NULL DEFAULT now(),
                "UpdatedUserId" BIGINT NULL,
                "DeletedAt" TIMESTAMPTZ NULL
            );

            CREATE UNIQUE INDEX IF NOT EXISTS "UX_Users_Email_Active"
                ON public."Users" (lower("Email"))
                WHERE "DeletedAt" IS NULL;
            """;

        _repositoryQuery.ExecuteSave(_connection, sql, new { });
        _logger.LogInformation("[User.EnsureFoundationSchema] schema Organizations/Users ok.");
    }

    public void EnsureSeedUser(string email, string displayName, string jobTitle, string passwordHash)
    {
        if (_useMemory)
        {
            if (DevUsersByEmail.ContainsKey(email))
                return;

            var id = Interlocked.Increment(ref _devIdSeq);
            var now = DateTime.UtcNow;
            var user = new User
            {
                Id = id,
                DisplayName = displayName,
                Email = email,
                PasswordHash = passwordHash,
                JobTitle = jobTitle,
                Status = "active",
                CreatedAt = now,
                UpdatedAt = now,
            };
            DevUsersByEmail[email] = user;
            DevUsersById[id] = user;
            _logger.LogInformation("[User.EnsureSeedUser] usuário inicial em memória: {Email}", email);
            return;
        }

        var existing = GetByEmail(email);
        if (existing is not null)
        {
            _logger.LogInformation("[User.EnsureSeedUser] já existe: {Email}", email);
            return;
        }

        const string orgSql = """
            INSERT INTO public."Organizations" ("Name", "Status", "CreatedAt", "UpdatedAt")
            VALUES (@Name, 'active', now(), now())
            RETURNING "OrganizationId"
            """;

        var orgId = _repositoryQuery.QueryScalar<long>(_connection, orgSql, new { Name = "Enterprise Platform" });

        const string userSql = """
            INSERT INTO public."Users"
                ("OrganizationId", "DisplayName", "Email", "PasswordHash", "JobTitle", "Status", "CreatedAt", "UpdatedAt")
            VALUES
                (@OrganizationId, @DisplayName, @Email, @PasswordHash, @JobTitle, 'active', now(), now())
            """;

        _repositoryQuery.ExecuteSave(_connection, userSql, new
        {
            OrganizationId = orgId,
            DisplayName = displayName,
            Email = email,
            PasswordHash = passwordHash,
            JobTitle = jobTitle,
        });

        _logger.LogInformation("[User.EnsureSeedUser] usuário inicial criado: {Email}", email);
    }

    private static User Clone(User source) => new()
    {
        Id = source.Id,
        DisplayName = source.DisplayName,
        Email = source.Email,
        PasswordHash = source.PasswordHash,
        JobTitle = source.JobTitle,
        Status = source.Status,
        CreatedAt = source.CreatedAt,
        CreatedUserId = source.CreatedUserId,
        UpdatedAt = source.UpdatedAt,
        UpdatedUserId = source.UpdatedUserId,
        DeletedAt = source.DeletedAt,
        Organization = source.Organization,
    };
}
