namespace EnterprisePlatform.Domain.Entities.Audit;

/// <summary>Evento administrativo / de segurança (sem conteúdo de mensagens).</summary>
public sealed class AuditEvent
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid? ActorUserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string? ResourceId { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
