namespace EnterprisePlatform.Application.Models.AccessControl;

public sealed record RoleSummary(Guid Id, Guid OrganizationId, string Name, string? Description);
