namespace TurnBasedGame.Contracts.GameService;

/// <summary>One participant's result within a finished game (<see cref="GameSessionFinishedEvent"/>).</summary>
/// <param name="PlayerId">The player.</param>
/// <param name="Standing">
/// The player's result by its name: <c>Won</c>, <c>Lost</c>, <c>Drew</c>, or <c>Undecided</c> — none, as in an aborted
/// game.
/// </param>
/// <param name="Rank">The 1-based placement, ties sharing one; null when the player has no result.</param>
/// <param name="Score">The player's points, in a game that counts them; null otherwise.</param>
public sealed record GameParticipantResult(Guid PlayerId, string Standing, int? Rank, decimal? Score);
