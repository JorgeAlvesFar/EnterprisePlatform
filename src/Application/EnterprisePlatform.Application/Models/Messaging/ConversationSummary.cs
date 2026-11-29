namespace EnterprisePlatform.Application.Models.Messaging;

public sealed record ConversationSummary(Guid Id, Guid OrganizationId, string Kind, string? Title, Guid? TeamId, DateTimeOffset CreatedAt);
