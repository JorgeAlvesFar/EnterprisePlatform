namespace EnterprisePlatform.Application.Models.Audit;

public sealed record AuditEventSummary(Guid Id, Guid OrganizationId, Guid? ActorUserId, string Action, string ResourceType, string? ResourceId, DateTimeOffset OccurredAt);
