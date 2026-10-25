namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when a player creates an invite to a duel.
/// Topic: chat-service.invite-created
/// </summary>
public sealed record InviteCreatedEvent : IntegrationEvent
{
    public Guid InviteId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid InviterId { get; init; }
    public Guid InviteeId { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
}
