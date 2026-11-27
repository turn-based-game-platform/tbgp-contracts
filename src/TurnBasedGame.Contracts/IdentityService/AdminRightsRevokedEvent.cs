namespace TurnBasedGame.Contracts.IdentityService;

/// <summary>
/// Published when an account loses the admin's rights: whatever it is signed in with as an admin ends; as a player it
/// stays signed in.
/// Topic: identity-service.admin-rights-revoked
/// </summary>
public sealed record AdminRightsRevokedEvent : IntegrationEvent
{
    /// <summary>The account's id — the subject of its tokens, the id every service knows the player by.</summary>
    public Guid AccountId { get; init; }
}
