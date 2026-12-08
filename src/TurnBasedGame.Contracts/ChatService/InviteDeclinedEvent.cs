namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when the invitee declines an invite: no game is made from it.
/// Topic: chat-service.invite-declined
/// </summary>
public sealed record InviteDeclinedEvent : IntegrationEvent
{
    /// <summary>The invite's id.</summary>
    public Guid InviteId { get; init; }

    /// <summary>The conversation the invite was made in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The player who invited.</summary>
    public Guid InviterId { get; init; }

    /// <summary>The player who was invited — the one who declined.</summary>
    public Guid InviteeId { get; init; }
}
