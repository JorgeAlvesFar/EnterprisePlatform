namespace EnterprisePlatform.Domain.Entities.Messaging;

/// <summary>Conversa (DM, grupo livre, equipe ou espaço institucional).</summary>
public sealed class Conversation
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string Kind { get; set; } = "Direct"; // Direct | Group | Team | Space
    public string? Title { get; set; }
    public Guid? TeamId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
