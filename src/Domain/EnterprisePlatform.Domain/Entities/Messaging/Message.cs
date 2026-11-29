namespace EnterprisePlatform.Domain.Entities.Messaging;

/// <summary>Mensagem — conteúdo pode ser cifrado; domínio guarda metadados.</summary>
public sealed class Message
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public Guid SenderUserId { get; set; }
    public DateTimeOffset SentAt { get; set; }
    public string? ContentCiphertext { get; set; }
}
