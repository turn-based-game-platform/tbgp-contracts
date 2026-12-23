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
  `Platform.Shared.Contracts`, available via a global `Using`). Init-only properties, no methods. Small
  value records an event carries (e.g. `GameParticipantView`) live next to it and stay logic-free.
- **Versioning:** the version is `<VersionPrefix>` in the project and its section of `CHANGELOG.md`, both in the
  release commit; every merge to `main` releases it, so a pull request from `develop` to `main` always raises it. Commits: `type(scope): description`, scope = the producing service (`chat`, `game`, `identity` — the
  folders `ChatService/`, `GameService/`, `IdentityService/`), `api` (the package's public API as a whole — its
  descriptions, its gate), `deps`, `workflows`, `release`; a document — `readme`, `claude`, `changelog`.
- **Namespaces = folder hierarchy:** `TurnBasedGame.Contracts.{ChatService|GameService|IdentityService}`.
  The .NET type name + namespace is the MassTransit urn — **renaming/moving a type is a breaking bus
  change**; coordinate producers + consumers (pre-release only).
- **No business logic, no EF, no MediatR, no MassTransit reference here** — just the message shapes.
- Keep `CHANGELOG.md` current (Keep a Changelog + SemVer). A merge to `main` publishes: the pipeline packs, tags the
  merge `vX.Y.Z` — first, holding the version to that commit: a run cut short is run again to finish, a later commit
  with the same version stops — pushes the package, then publishes the version's release page on GitHub from its
  changelog section (a
  version already released, one not above the last, one without a section or one whose release before never ran
  publishes nothing).
- File-scoped namespaces, primary constructors where applicable, `dotnet format` clean (CI gate:
  whitespace, style and analyzers).
- **The shared checks:** `Platform.Shared.Build` is a global package reference (`Directory.Packages.props`) — analyzers
  as errors, the C# style, the banned APIs, the reference checks, the audit of vulnerable packages (its settings in
  `Directory.Packages.props` and `.editorconfig` the platform's text — a restore and an editor read no package, the
  build checks both). The package is a
  public API (`PlatformPublicApi` in its project): every event, every value record and every member is described —
  who publishes it, what it means, what a null says — and an undescribed one is an error (CS1591; a record's parameter
  left out of its description, CS1573).
- **CI:** `.github/workflows/pr-pipeline.yml` — restore (the platform's packages read with the run's own token, no
  secret), gitleaks over the commits it checks (the platform's text rules
  from the shared checks' package, extending this repository's `.gitleaks.toml`), actionlint with shellcheck over the
  workflows (its image pinned by digest), build, the format gate — runs on a
  pull request to `develop` or `main` (a change comes in only so, from a feature branch to `develop`; the job
  `build-format` is required by the branches' ruleset) and on the merge's push; `main-pipeline.yml` publishes on a merge
  to `main` — the package with the attestation of its build (`actions/attest`, kept by GitHub — `gh attestation
  verify`) — and tags it `vX.Y.Z`, never moved or deleted (a ruleset); the version a merge to `main` would release is
  checked by both — the pull request to `main` and the release (`.github/scripts/release-version.sh`). Every action a workflow calls is pinned by its commit, its
  version in a comment, which Dependabot moves on (`.github/dependabot.yml`).

## Consumers
`identity`, `chat`, `game`, `notification` and both BFFs (`user-bff`, `admin-bff` — the identity events that end an
account's sessions) reference this package. The services also keep `Platform.Shared.Contracts` for the
`IntegrationEvent` base and their own internal events (e.g. identity's `EmailConfirmationRequestedEvent`).

## Build
```bash
dotnet build
dotnet format
```
