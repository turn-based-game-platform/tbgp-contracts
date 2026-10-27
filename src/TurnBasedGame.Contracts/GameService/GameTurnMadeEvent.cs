namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a player makes a turn (EndTurn, Finish or a game move). Carries a per-participant
/// server-filtered view of the resulting state, which Notification pushes to each player in realtime.
/// Topic: game-service.game-turn-made
/// </summary>
public sealed record GameTurnMadeEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (e.g. "tictactoe"), so the client picks the right renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    public int StepNumber { get; init; }
    public Guid ActedByParticipantId { get; init; }
    public string Action { get; init; } = string.Empty;
    public Guid NextTurnParticipantId { get; init; }

    /// <summary>
    /// Each participant's own server-filtered view of the state after this turn. Notification delivers
    /// each entry to its <c>user:{PlayerId}</c> group; hidden information is already stripped per player
    /// by the game processor, so a participant only ever receives what they are allowed to see.
    /// </summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
