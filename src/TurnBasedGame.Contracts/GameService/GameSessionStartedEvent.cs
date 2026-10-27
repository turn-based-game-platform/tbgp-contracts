namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published when a GameSession starts — at creation for games without a setup phase, or once every
/// player has submitted a valid setup. Carries each participant's own server-filtered view of the
/// starting position (<see cref="Views"/>), so play can begin without a round-trip.
/// Topic: game-service.game-session-started
/// </summary>
public sealed record GameSessionStartedEvent : IntegrationEvent
{
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (e.g. "reversi"), so the client picks the right renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    public string OriginType { get; init; } = string.Empty;
    public Guid OriginId { get; init; }
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();
    public Guid FirstTurnParticipantId { get; init; }

    /// <summary>Each participant's own view of the starting position, delivered to its <c>user:{PlayerId}</c> group.</summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
