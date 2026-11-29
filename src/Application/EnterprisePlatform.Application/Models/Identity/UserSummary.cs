namespace EnterprisePlatform.Application.Models.Identity;

public sealed record UserSummary(Guid Id, Guid OrganizationId, string DisplayName, string Email, bool IsActive);
