namespace EnterprisePlatform.Domain.Entities.Media;

public sealed class MediaAsset
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid UploadedByUserId { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
