namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when a player invites the other player of a conversation to a game; the notification
/// service tells the invitee. Topic: chat-service.invite-created
/// </summary>
public sealed record InviteCreatedEvent : IntegrationEvent
{
    /// <summary>The invite's id.</summary>
    public Guid InviteId { get; init; }

    /// <summary>The conversation the invite was made in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The player who invites.</summary>
    public Guid InviterId { get; init; }

    /// <summary>The player invited.</summary>
    public Guid InviteeId { get; init; }

    /// <summary>When the invite stops being accepted (UTC) — a few minutes after it was made.</summary>
    public DateTime ExpiresAtUtc { get; init; }
}
