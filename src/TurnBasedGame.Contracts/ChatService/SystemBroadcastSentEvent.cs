namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when an admin sends a system broadcast to a conversation.
/// Topic: chat-service.system-broadcast-sent
/// </summary>
public sealed record SystemBroadcastSentEvent : IntegrationEvent
{
    public Guid ConversationId { get; init; }
    public Guid MessageId { get; init; }
    public string BodyPreview { get; init; } = string.Empty;
    public Guid IssuedByAdminId { get; init; }
}
