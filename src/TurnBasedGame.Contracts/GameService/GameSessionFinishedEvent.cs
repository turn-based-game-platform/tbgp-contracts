namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a GameSession finishes (player Finish or admin force-finish). Carries the full
/// outcome: how it ended plus each participant's result slice.
/// Topic: game-service.game-session-finished
/// </summary>
public sealed record GameSessionFinishedEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }

    /// <summary>How the game ended — the <c>GameEndKind</c> (<c>Decided</c>/<c>Draw</c>/<c>Aborted</c>).</summary>
    public string FinalStatus { get; init; } = string.Empty;

    /// <summary>Open, game- or platform-specific reason code for the ending (e.g. "AllShipsSunk", "AdminForceFinish"); null if none.</summary>
    public string? Reason { get; init; }

    /// <summary>The participating players (roster convenience; the authoritative per-player outcome is <see cref="Results"/>).</summary>
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();

    /// <summary>Each participant's result (standing / rank / score). Empty for an aborted game with no result.</summary>
    public IReadOnlyList<GameParticipantResult> Results { get; init; } = Array.Empty<GameParticipantResult>();
}
