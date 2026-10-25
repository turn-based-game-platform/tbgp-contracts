namespace TurnBasedGame.Contracts.IdentityService;

/// <summary>
/// Published when an admin bans a player.
/// Topic: identity-service.user-banned
/// </summary>
public sealed record UserBannedEvent : IntegrationEvent
{
    public Guid PlayerId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public Guid BannedByAdminId { get; init; }
}
