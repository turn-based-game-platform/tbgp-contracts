namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a GameSession is created and started (triggered by InviteAccepted).
/// Topic: game-service.game-session-started
/// </summary>
public sealed record GameSessionStartedEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }
    public string OriginType { get; init; } = string.Empty;
    public Guid OriginId { get; init; }
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();
    public Guid FirstTurnParticipantId { get; init; }
}
