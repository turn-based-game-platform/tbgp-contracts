namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when the inviter cancels their own pending invite.
/// Topic: chat-service.invite-cancelled
/// </summary>
public sealed record InviteCancelledEvent : IntegrationEvent
{
    public Guid InviteId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid InviterId { get; init; }
    public Guid InviteeId { get; init; }
}
