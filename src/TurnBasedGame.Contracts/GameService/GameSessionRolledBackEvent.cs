namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published by the game service when an admin rolls a game back to an earlier step: it is in progress again (a
/// finished game re-opened, its outcome cleared) with the board and the turn as they stood right after that step, and
/// each participant gets their own view of it. Topic: game-service.game-session-rolled-back
/// </summary>
public sealed record GameSessionRolledBackEvent : IntegrationEvent
{
    /// <summary>The game's id.</summary>
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (<c>battleship</c>), so the client picks the renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    /// <summary>The step the game now stands at; 0 — the position play began from.</summary>
    public int StepNumber { get; init; }

    /// <summary>The player whose turn it is now.</summary>
    public Guid CurrentTurnParticipantId { get; init; }

    /// <summary>Each participant's own view of the restored state, delivered to its <c>user:{PlayerId}</c> group.</summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
