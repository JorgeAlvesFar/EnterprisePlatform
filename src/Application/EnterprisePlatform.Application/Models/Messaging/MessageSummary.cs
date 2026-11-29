namespace EnterprisePlatform.Application.Models.Messaging;

public sealed record MessageSummary(Guid Id, Guid ConversationId, Guid SenderUserId, DateTimeOffset SentAt);
