namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when a pending invite is found past its deadline — when a new invite is made in its
/// conversation (nothing watches the clock). Topic: chat-service.invite-expired
/// </summary>
public sealed record InviteExpiredEvent : IntegrationEvent
{
    /// <summary>The invite's id.</summary>
    public Guid InviteId { get; init; }

    /// <summary>The conversation the invite was made in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The player who invited.</summary>
    public Guid InviterId { get; init; }

    /// <summary>The player who was invited.</summary>
    public Guid InviteeId { get; init; }
}
