namespace EnterprisePlatform.Domain.Entities.Realtime;

public sealed class Presence
{
    public Guid UserId { get; set; }
    public Guid OrganizationId { get; set; }
    public string Status { get; set; } = "Offline";
    public DateTimeOffset UpdatedAt { get; set; }
}
