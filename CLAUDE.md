# tbgp-contracts — AI Agent Instructions

## Project Type
.NET 10 contracts-only class library. **No logic, no dependencies beyond `Platform.Shared.Contracts`.**
Published as the NuGet package `TurnBasedGame.Contracts` to GitHub Packages (`turn-based-game-platform` org).

## Purpose
Holds the platform's **product** RabbitMQ integration events (Chat, Game, Identity) as immutable
`record`s extending `IntegrationEvent`. Extracted from the generic `Platform.Shared.*` so the shared
libs stay product-agnostic (only the `IntegrationEvent` envelope stays there, referenced here).

## Rules
- **Every event is an immutable `sealed record` extending `IntegrationEvent`** (from
  `Platform.Shared.Contracts`, available via a global `Using`). Init-only properties, no methods.
- **Namespaces = folder hierarchy:** `TurnBasedGame.Contracts.{ChatService|GameService|IdentityService}`.
  The .NET type name + namespace is the MassTransit urn — **renaming/moving a type is a breaking bus
  change**; coordinate producers + consumers (pre-release only).
- **No business logic, no EF, no MediatR, no MassTransit reference here** — just the message shapes.
- Keep `CHANGELOG.md` current (Keep a Changelog + SemVer). Publish on a `v*` tag.
- File-scoped namespaces, primary constructors where applicable, `dotnet format` clean (CI gate:
  whitespace + style).

## Consumers
`identity`, `chat`, `game`, `notification` reference this package (BFFs do not). They also keep
`Platform.Shared.Contracts` for the `IntegrationEvent` base and their own internal events (e.g. identity's
`EmailConfirmationRequestedEvent`).

## Build
```bash
dotnet build
dotnet format
```
