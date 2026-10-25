namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when an invite expires (TTL reached, system-driven).
/// Topic: chat-service.invite-expired
/// </summary>
public sealed record InviteExpiredEvent : IntegrationEvent
{
    public Guid InviteId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid InviterId { get; init; }
    public Guid InviteeId { get; init; }
}
