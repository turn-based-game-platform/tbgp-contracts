namespace TurnBasedGame.Contracts.IdentityService;

/// <summary>
/// Published when an account is closed — by its owner or by an admin: it may no longer sign in, and whatever it is
/// signed in with ends.
/// Topic: identity-service.account-deactivated
/// </summary>
public sealed record AccountDeactivatedEvent : IntegrationEvent
{
    /// <summary>The account's id — the subject of its tokens, the id every service knows the player by.</summary>
    public Guid AccountId { get; init; }
}
