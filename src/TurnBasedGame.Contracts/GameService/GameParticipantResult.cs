namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// One participant's result within a finished game (<see cref="GameSessionFinishedEvent"/>):
/// <see cref="Standing"/> is <c>Won</c>/<c>Lost</c>/<c>Drew</c>/<c>Undecided</c>, <see cref="Rank"/> is
/// the 1-based placement (ties share a rank) and <see cref="Score"/> is for points-based games. Rank
/// and score are null when the player has no result (an aborted / undecided game).
/// </summary>
public sealed record GameParticipantResult(Guid PlayerId, string Standing, int? Rank, decimal? Score);
