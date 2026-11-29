using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class AuditEvent : Entity
{
    [Column("OrganizationId")]
    public Organization? Organization { get; set; }
    [Column("ActorUserId")]
    public User? ActorUser { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string? ResourceId { get; set; }
    public DateTime OccurredAt { get; set; }
}
