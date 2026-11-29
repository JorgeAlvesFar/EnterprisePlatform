namespace EnterprisePlatform.Application.Models.Organization;

public sealed record DepartmentSummary(Guid Id, Guid OrganizationId, Guid? ParentDepartmentId, string Name);
