namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when a player sends a message in a conversation; the notification service pushes it to
/// the recipient. Topic: chat-service.message-sent
/// </summary>
public sealed record MessageSentEvent : IntegrationEvent
{
    /// <summary>The conversation the message is in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The message's id — the whole message is read from the chat service by it.</summary>
    public Guid MessageId { get; init; }

    /// <summary>The player who sent it.</summary>
    public Guid SenderId { get; init; }

    /// <summary>The other player of the conversation.</summary>
    public Guid RecipientId { get; init; }

    /// <summary>
    /// The start of the message's text: at most 120 UTF-16 units, cut between two graphemes, never inside one; the whole
    /// text when it is shorter. Content — a consumer never logs it.
    /// </summary>
    public string BodyPreview { get; init; } = string.Empty;

    /// <summary>When the message was sent (UTC).</summary>
    public DateTime SentAtUtc { get; init; }
}
