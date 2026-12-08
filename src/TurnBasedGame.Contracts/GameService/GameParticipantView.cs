using System.Text.Json;

namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// One participant's own view of a game's state, within a game's start, turn or rollback event: the notification
/// service pushes each player their own and no one else's; the client picks its renderer by the event's game type and
/// reads the view as that game's view.
/// </summary>
/// <param name="PlayerId">The player the view is for.</param>
/// <param name="View">
/// What the player may see, as structured JSON in the game's own view contract (never a JSON-encoded string): the game
/// takes out what is hidden from this player before it leaves the server.
/// </param>
public sealed record GameParticipantView(Guid PlayerId, JsonElement View);
