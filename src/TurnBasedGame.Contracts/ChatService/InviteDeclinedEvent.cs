namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when the invitee declines an invite.
/// Topic: chat-service.invite-declined
/// </summary>
public sealed record InviteDeclinedEvent : IntegrationEvent
{
    public Guid InviteId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid InviterId { get; init; }
    public Guid InviteeId { get; init; }
}
