namespace EnterprisePlatform.Application.Models.AccessControl;

public sealed record AccessPolicySummary(Guid Id, Guid OrganizationId, string Name, string Classification);
