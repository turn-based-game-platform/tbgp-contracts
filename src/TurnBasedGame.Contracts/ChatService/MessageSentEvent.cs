namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when a player sends a message in a conversation.
/// Topic: chat-service.message-sent
/// </summary>
public sealed record MessageSentEvent : IntegrationEvent
{
    public Guid ConversationId { get; init; }
    public Guid MessageId { get; init; }
    public Guid SenderId { get; init; }
    public Guid RecipientId { get; init; }
    public string BodyPreview { get; init; } = string.Empty;
    public DateTime SentAtUtc { get; init; }
}
