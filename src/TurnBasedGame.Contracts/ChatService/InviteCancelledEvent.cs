namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when the inviter cancels their own pending invite: no game is made from it.
/// Topic: chat-service.invite-cancelled
/// </summary>
public sealed record InviteCancelledEvent : IntegrationEvent
{
    /// <summary>The invite's id.</summary>
    public Guid InviteId { get; init; }

    /// <summary>The conversation the invite was made in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The player who invited — the one who cancelled.</summary>
    public Guid InviterId { get; init; }

    /// <summary>The player who was invited.</summary>
    public Guid InviteeId { get; init; }
}
