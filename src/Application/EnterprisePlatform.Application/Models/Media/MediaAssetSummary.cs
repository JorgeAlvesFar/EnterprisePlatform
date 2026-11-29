namespace EnterprisePlatform.Application.Models.Media;

public sealed record MediaAssetSummary(Guid Id, Guid OrganizationId, Guid UploadedByUserId, string ContentType, long SizeBytes, DateTimeOffset CreatedAt);
