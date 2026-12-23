<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset=".github/assets/mark-dark.svg">
    <img alt="" src=".github/assets/mark-light.svg" width="96" height="96">
  </picture>
</p>

# TurnBasedGame.Contracts

The **product** RabbitMQ integration event contracts for the Turn-Based Game Platform — the immutable
`record` messages that services produce and consume across the bus, without a compile-time dependency
on each other.

These contracts were extracted out of the generic `Platform.Shared.*` libraries so the shared platform
stays product-agnostic: the generic **`IntegrationEvent`** envelope (EventId / OccurredAtUtc / TraceId /
CorrelationId) remains in `Platform.Shared.Contracts` and is consumed here as a dependency; the
product-specific events live in this package.

## Stack

- .NET 10, C# 14 — a contracts-only class library (no logic).
- Depends on `Platform.Shared.Contracts` (GitHub Packages, `platform-shared` org) for `IntegrationEvent`.
- Published as the NuGet package **`TurnBasedGame.Contracts`** to GitHub Packages (`turn-based-game-platform` org).

## Events

| Namespace | Events |
|---|---|
| `TurnBasedGame.Contracts.ChatService` | `InviteCreatedEvent`, `InviteAcceptedEvent`, `InviteDeclinedEvent`, `InviteCancelledEvent`, `InviteExpiredEvent`, `MessageSentEvent`, `SystemBroadcastSentEvent` |
| `TurnBasedGame.Contracts.GameService` | `GameSessionStartedEvent`, `GameTurnMadeEvent`, `GameSessionFinishedEvent`, `GameSessionRolledBackEvent` (+ the value records they carry: `GameParticipantView`, `GameParticipantResult`) |
| `TurnBasedGame.Contracts.IdentityService` | `UserBannedEvent`, `AccountDeactivatedEvent`, `AdminRightsRevokedEvent`, `AccountCredentialsChangedEvent` |

Every event and every value it carries is described where it is declared — who publishes it, what each member
means, what a null says — and the package's build holds it so: an undescribed public member is an error.

> **MassTransit note:** the message's .NET type (namespace + name) determines its exchange/urn. These
> events moved from `Platform.Shared.Contracts.*` to `TurnBasedGame.Contracts.*`, which changes the urn —
> all producers and consumers were retargeted together (pre-release, no compatibility window required).

## Build

Restoring takes the platform's packages from GitHub Packages, which asks for a token even for a public package — a
classic one with `read:packages`: [how to give it](https://github.com/turn-based-game-platform/tbgp-deploy#build-a-service-from-source).

```bash
dotnet build
```

## Versioning

SemVer, the project's `<VersionPrefix>`. A change comes in from a feature branch to `develop`; a merge to `main`
publishes the version (see `.github/workflows/main-pipeline.yml`): the package with the attestation of its build
(`gh attestation verify <the package's file> --owner turn-based-game-platform`), the tag `vX.Y.Z` and the version's
release page on GitHub, made of its `CHANGELOG.md` section (a version already released, one not above the last, one
without a section or one whose release before never ran publishes nothing). Independent of the `Platform.Shared.*`
lockstep version.

## License

AGPLv3
