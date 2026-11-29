using EnterprisePlatform.Domain.Entities.Base;
using Repository.ADO.Attributes;

namespace EnterprisePlatform.Domain.Entities;

public class Message : Entity
{
    [Column("ConversationId")]
    public Conversation? Conversation { get; set; }
    [Column("SenderUserId")]
    public User? SenderUser { get; set; }
    public string? ContentCiphertext { get; set; }
}
