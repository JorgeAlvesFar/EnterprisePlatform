namespace EnterprisePlatform.Application.Models.Organization;

public sealed record TeamSummary(Guid Id, Guid OrganizationId, Guid? DepartmentId, string Name);
