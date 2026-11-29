namespace EnterprisePlatform.Application.Models.Organization;

public sealed record OrganizationSummary(Guid Id, string Name, DateTimeOffset CreatedAt);
