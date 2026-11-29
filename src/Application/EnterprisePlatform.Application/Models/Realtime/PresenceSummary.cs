namespace EnterprisePlatform.Application.Models.Realtime;

public sealed record PresenceSummary(Guid UserId, Guid OrganizationId, string Status, DateTimeOffset UpdatedAt);
