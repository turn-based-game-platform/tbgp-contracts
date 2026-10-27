using System.Text.Json;

namespace TurnBasedGame.Contracts.GameService;

/// <summary>
/// One participant's server-filtered per-player view within a <see cref="GameTurnMadeEvent"/>.
/// <see cref="View"/> is that player's projection as structured JSON in the game's own view contract
/// (never a JSON-encoded string) — the anti-cheat boundary, with hidden information already stripped by
/// the game processor. Notification routes each participant their own slice to <c>user:{PlayerId}</c>;
/// the client picks its renderer by the event's game type and reads the view as that game's view type.
/// </summary>
public sealed record GameParticipantView(Guid PlayerId, JsonElement View);
