namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published by the chat service when the invitee accepts an invite: the game service creates the game from it, the
/// notification service tells both players. Topic: chat-service.invite-accepted
/// </summary>
public sealed record InviteAcceptedEvent : IntegrationEvent
{
    /// <summary>The invite's id — the origin of the game made from it, one game per invite.</summary>
    public Guid InviteId { get; init; }

    /// <summary>The conversation the invite was made in.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>The player who invited — the game's first seat.</summary>
    public Guid InviterId { get; init; }

    /// <summary>The player who accepted — the game's second seat.</summary>
    public Guid InviteeId { get; init; }

    /// <summary>
    /// The game the inviter proposed, as JSON text: an object naming its <c>gameType</c> and the game's options;
    /// <c>{}</c> when none was proposed — the stub game. The game service reads it once and refuses, without a game, a
    /// proposal it cannot make one from.
    /// </summary>
    public string ProposedConfig { get; init; } = "{}";
}
