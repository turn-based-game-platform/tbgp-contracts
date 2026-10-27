namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when an admin rolls a session back to an earlier step. The session is in progress again (a
/// finished game is re-opened, its outcome cleared) with the board and turn as they stood right after
/// that step; carries each participant's own server-filtered view of that restored state.
/// Topic: game-service.game-session-rolled-back
/// </summary>
public sealed record GameSessionRolledBackEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (e.g. "battleship"), so the client picks the right renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    /// <summary>The step the session now stands at.</summary>
    public int StepNumber { get; init; }

    public Guid CurrentTurnParticipantId { get; init; }

    /// <summary>Each participant's own view of the restored state, delivered to its <c>user:{PlayerId}</c> group.</summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
