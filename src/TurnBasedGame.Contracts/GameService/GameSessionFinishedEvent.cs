namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a GameSession finishes (player Finish or admin force-finish).
/// Topic: game-service.game-session-finished
/// </summary>
public sealed record GameSessionFinishedEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }
    public string FinalStatus { get; init; } = string.Empty;
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();
}
