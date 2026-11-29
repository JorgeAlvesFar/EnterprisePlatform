using EnterprisePlatform.Application.Abstractions.AccessControl;
using EnterprisePlatform.Application.Abstractions.Audit;
using EnterprisePlatform.Application.Abstractions.Cryptography;
using EnterprisePlatform.Application.Abstractions.Identity;
using EnterprisePlatform.Application.Abstractions.Media;
using EnterprisePlatform.Application.Abstractions.Messaging;
using EnterprisePlatform.Application.Abstractions.Organization;
using EnterprisePlatform.Application.Abstractions.Realtime;
using EnterprisePlatform.Application.Models.AccessControl;
using EnterprisePlatform.Application.Models.Audit;
using EnterprisePlatform.Application.Models.Cryptography;
using EnterprisePlatform.Application.Models.Identity;
using EnterprisePlatform.Application.Models.Media;
using EnterprisePlatform.Application.Models.Messaging;
using EnterprisePlatform.Application.Models.Organization;
using EnterprisePlatform.Application.Models.Realtime;

namespace EnterprisePlatform.Application.Abstractions;

/// <summary>Stubs para ambientes sem connection string (shell local sem banco).</summary>
public sealed class NullUserReadStore : IUserReadStore
{
    public Task<UserSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<UserSummary?>(null);
}

public sealed class NullOrganizationReadStore : IOrganizationReadStore
{
    public Task<OrganizationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<OrganizationSummary?>(null);
}

public sealed class NullDepartmentReadStore : IDepartmentReadStore
{
    public Task<DepartmentSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<DepartmentSummary?>(null);
}

public sealed class NullTeamReadStore : ITeamReadStore
{
    public Task<TeamSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<TeamSummary?>(null);
}

public sealed class NullRoleReadStore : IRoleReadStore
{
    public Task<RoleSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<RoleSummary?>(null);
}

public sealed class NullAccessPolicyReadStore : IAccessPolicyReadStore
{
    public Task<AccessPolicySummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<AccessPolicySummary?>(null);
}

public sealed class NullConversationReadStore : IConversationReadStore
{
    public Task<ConversationSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<ConversationSummary?>(null);
}

public sealed class NullMessageReadStore : IMessageReadStore
{
    public Task<MessageSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<MessageSummary?>(null);
}

public sealed class NullPresenceReadStore : IPresenceReadStore
{
    public Task<PresenceSummary?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) => Task.FromResult<PresenceSummary?>(null);
}

public sealed class NullMediaAssetReadStore : IMediaAssetReadStore
{
    public Task<MediaAssetSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<MediaAssetSummary?>(null);
}

public sealed class NullKeyMaterialReadStore : IKeyMaterialReadStore
{
    public Task<KeyMaterialSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<KeyMaterialSummary?>(null);
}

public sealed class NullAuditEventReadStore : IAuditEventReadStore
{
    public Task<AuditEventSummary?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult<AuditEventSummary?>(null);
}
