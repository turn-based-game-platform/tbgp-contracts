namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when an admin posts a system message to a conversation — a message of no player's.
/// Topic: chat-service.system-broadcast-sent
/// </summary>
public sealed record SystemBroadcastSentEvent : IntegrationEvent
{
    /// <summary>The conversation the message is in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The message's id — the whole message is read from the chat service by it.</summary>
    public Guid MessageId { get; init; }

    /// <summary>
    /// The start of the message's text: at most 120 UTF-16 units, cut between two graphemes, never inside one; the whole
    /// text when it is shorter. Content — a consumer never logs it.
    /// </summary>
    public string BodyPreview { get; init; } = string.Empty;

    /// <summary>The account of the admin who posted it.</summary>
    public Guid IssuedByAdminId { get; init; }
}
