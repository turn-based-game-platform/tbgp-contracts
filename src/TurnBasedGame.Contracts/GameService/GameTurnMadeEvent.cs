namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// Published by the game service when a player makes a turn — a move, an end of turn or a finish — with each
/// participant's own view of the state it left, which the notification service pushes to each player.
/// Topic: game-service.game-turn-made
/// </summary>
public sealed record GameTurnMadeEvent : IntegrationEvent
{
    /// <summary>The game's id.</summary>
    public Guid GameSessionId { get; init; }

    /// <summary>The game's type key (<c>tictactoe</c>), so the client picks the renderer for <see cref="Views"/>.</summary>
    public string GameType { get; init; } = string.Empty;

    /// <summary>The game's step after this turn: 1 after the first.</summary>
    public int StepNumber { get; init; }

    /// <summary>The player who made the turn.</summary>
    public Guid ActedByParticipantId { get; init; }

    /// <summary>What the turn was, by its name: <c>Move</c>, <c>EndTurn</c> or <c>Finish</c>.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>The player whose turn it is now; when this turn ended the game, the player who made it.</summary>
    public Guid NextTurnParticipantId { get; init; }

    /// <summary>
    /// Each participant's own view of the state after this turn, delivered to that player alone: the game takes out
    /// what is hidden from each before it leaves the server.
    /// </summary>
    public IReadOnlyList<GameParticipantView> Views { get; init; } = Array.Empty<GameParticipantView>();
}
