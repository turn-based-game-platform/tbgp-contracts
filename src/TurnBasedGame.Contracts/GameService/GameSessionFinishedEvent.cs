namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published by the game service when a game ends — by the move that decides it, a player's finish, or an admin's
/// force-finish — with its whole outcome: how it ended and each participant's result.
/// Topic: game-service.game-session-finished
/// </summary>
public sealed record GameSessionFinishedEvent : IntegrationEvent
{
    /// <summary>The game's id.</summary>
    public Guid GameSessionId { get; init; }

    /// <summary>How the game ended, by its name: <c>Decided</c>, <c>Draw</c> or <c>Aborted</c> (no result).</summary>
    public string FinalStatus { get; init; } = string.Empty;

    /// <summary>
    /// Why it ended, an open code of the game or the platform (<c>AllShipsSunk</c>, <c>AdminForceFinish</c>); null when
    /// the ending names none.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>The participating players (roster convenience; the authoritative per-player outcome is <see cref="Results"/>).</summary>
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();

    /// <summary>Each participant's result (standing / rank / score). Empty for an aborted game with no result.</summary>
    public IReadOnlyList<GameParticipantResult> Results { get; init; } = Array.Empty<GameParticipantResult>();
}
