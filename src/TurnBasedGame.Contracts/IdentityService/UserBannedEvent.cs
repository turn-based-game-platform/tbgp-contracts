namespace TurnBasedGame.Contracts.IdentityService;

/// <summary>
/// Published by the identity service when an admin bans a player: the account may no longer sign in, and whatever it
/// is signed in with ends — the player is told why first. Topic: identity-service.user-banned
/// </summary>
public sealed record UserBannedEvent : IntegrationEvent
{
    /// <summary>The banned player's account id — the subject of its tokens, the id every service knows the player by.</summary>
    public Guid PlayerId { get; init; }

    /// <summary>The admin's reason, free text of at most 500 characters, shown to the player; never logged.</summary>
    public string Reason { get; init; } = string.Empty;

    /// <summary>The account of the admin who banned the player.</summary>
    public Guid BannedByAdminId { get; init; }
}
