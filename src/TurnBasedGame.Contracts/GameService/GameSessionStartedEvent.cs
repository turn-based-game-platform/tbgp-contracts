namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published by the game service when a game starts — at its creation for a game without a setup phase, or once every
/// player has placed a valid setup — with each participant's own view of the starting position, so play begins without
/// a round trip. Topic: game-service.game-session-started
/// </summary>
public sealed record GameSessionStartedEvent : IntegrationEvent
{
    /// <summary>The game's id.</summary>
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (<c>reversi</c>), so the client picks the renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    /// <summary>What the game was made from, by its name: <c>Invite</c> today.</summary>
    public string OriginType { get; init; } = string.Empty;

    /// <summary>The id of what the game was made from — the invite's.</summary>
    public Guid OriginId { get; init; }

    /// <summary>The players, in their turn order: the first plays first, and a game may give the order a meaning.</summary>
    public IReadOnlyList<Guid> ParticipantIds { get; init; } = Array.Empty<Guid>();

    /// <summary>The player whose turn is first.</summary>
    public Guid FirstTurnParticipantId { get; init; }

    /// <summary>Each participant's own view of the starting position, delivered to its <c>user:{PlayerId}</c> group.</summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
