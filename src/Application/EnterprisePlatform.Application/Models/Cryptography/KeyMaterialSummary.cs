namespace EnterprisePlatform.Application.Models.Cryptography;

public sealed record KeyMaterialSummary(Guid Id, Guid OrganizationId, Guid? UserId, string Purpose, DateTimeOffset CreatedAt, DateTimeOffset? RevokedAt);
