namespace TurnBasedGame.Contracts.IdentityService;

/// <summary>
/// Published when what an account signs in with changes — its password, changed or reset, or its e-mail address:
/// whatever it was signed in with elsewhere ends; it signs in again with the new one.
/// Topic: identity-service.account-credentials-changed
/// </summary>
public sealed record AccountCredentialsChangedEvent : IntegrationEvent
{
    /// <summary>The account's id — the subject of its tokens, the id every service knows the player by.</summary>
    public Guid AccountId { get; init; }
}
