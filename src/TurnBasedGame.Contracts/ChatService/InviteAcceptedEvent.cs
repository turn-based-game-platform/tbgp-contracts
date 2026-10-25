namespace TurnBasedGame.Contracts.ChatService;

/// <summary>
/// Published when the invitee accepts an invite. This is the trigger for GameSession creation.
/// Topic: chat-service.invite-accepted
/// </summary>
public sealed record InviteAcceptedEvent : IntegrationEvent
{
    public Guid InviteId { get; init; }
    public Guid ConversationId { get; init; }
    public Guid InviterId { get; init; }
    public Guid InviteeId { get; init; }
    public string ProposedConfig { get; init; } = "{}";
}
