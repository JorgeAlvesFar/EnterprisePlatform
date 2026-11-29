namespace EnterprisePlatform.Domain.Entities.Media;

/// <summary>Sessão de voz / compartilhamento de tela (placeholder).</summary>
public sealed class CallSession
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
}
