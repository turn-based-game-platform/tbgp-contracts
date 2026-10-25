namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a player makes a turn (EndTurn, Finish or a game move).
/// Topic: game-service.game-turn-made
/// </summary>
public sealed record GameTurnMadeEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }
    public int StepNumber { get; init; }
    public Guid ActedByParticipantId { get; init; }
    public string Action { get; init; } = string.Empty;
    public Guid NextTurnParticipantId { get; init; }
}
