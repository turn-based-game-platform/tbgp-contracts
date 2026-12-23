# Changelog

All notable changes to `TurnBasedGame.Contracts` are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- **A release is a merge to `main`:** the version is the project's `<VersionPrefix>`, raised by the pull request from
  `develop` to `main` with its section here; its merge has the pipeline pack the package, tag the merge `vX.Y.Z`,
  publish it and make the release page — the tag first: no one moves it, so it holds the version to that commit, a run
  cut short is run again to finish, and a later commit with the same version stops. A version tagged on another commit,
  one not above the last, one without its section or one whose section before is not the last release stops it before
  anything is published — GitHub keeps one pending run of a release and drops the one before it for the next, so a
  release that never ran is run first; the pull request to `main` checks the same before its merge
  (`.github/scripts/release-version.sh`, run by both). Changes come from a feature branch to `develop`.
- **The checks read the workflows too** (actionlint, with shellcheck over their scripts): the release's runs only on a
  merge to `main`, so a mistake in it showed at a release.

### Security

- **The workflows call every action by its commit**, not by a tag its author could move to other code, its version in
  a comment; Dependabot proposes the next one by a pull request (`.github/dependabot.yml`).
- **No long-lived token in the pipelines:** the platform's packages are read with the run's own token, not a personal
  access token kept as a secret.
- **The package carries the attestation of its build** (`actions/attest`, a provenance the release signs with the run's
  own identity, kept by GitHub): that the package is this workflow's build of this commit —
  `gh attestation verify <the package's file> --owner turn-based-game-platform`.

### Dependencies

- **Platform.Shared 1.41.0** (breaking), past 1.39.0: the package depends on `Platform.Shared.Contracts` 1.41.0 — a
  consumer takes the libraries 1.41.0 at least; the C# style comes with the shared checks — a namespace file-scoped
  and every statement's body in braces are errors, `var` and a primary constructor are suggested — where
  `.editorconfig` held it so far; a vulnerable package, transitive ones too, fails the restore — its settings are in
  `Directory.Packages.props`, as a restore reads none of a package's — and the shared checks hold them and
  `.editorconfig` to the platform's text. The events are the same.

## [1.4.0] - 2026-12-08

Every event and every value it carries described — who publishes it, what each member means, what a null says — and
the package's build holding it so; the events themselves are the same. A consumer takes the platform's libraries at
1.39.0 or later with it.

### Changed

- **Every event and every value it carries is described:** who publishes it and when, what each member means, its
  bounds and what a null says — read where an event is declared, and shown by an IDE beside the member. The package's
  build holds it: an undescribed public member is an error. The events themselves are the same.

### Dependencies

- **Platform.Shared.Contracts and the platform's shared checks 1.39.0**, past 1.30.0: a consumer takes the libraries
  at 1.39.0 or later with this version.

## [1.3.0] - 2026-11-30

One event of the identity service — what an account signs in with changed — so that whatever it was signed in with
elsewhere ends at once; only added, nothing that exists changes.

### Added

- **What an account signs in with changed — an event** (identity): `AccountCredentialsChangedEvent`, naming the account —
  its id, the subject of its tokens — when its password is changed or reset or its e-mail address changes; whatever it
  was signed in with elsewhere can end at once. Only added: nothing that exists changes.

## [1.2.0] - 2026-11-27

Two events of the identity service — an account closed, an admin's rights taken — so that whatever the account is
signed in with ends at once; only added, nothing that exists changes. The package is now built under the platform's
shared checks, and every version gets a release page.

### Added

- **An account closed and an admin's rights taken are events now** (identity): `AccountDeactivatedEvent` and
  `AdminRightsRevokedEvent`, each naming the account — its id, the subject of its tokens. Whatever the account is signed
  in with can end at once, as a ban's event already allowed. Only added: nothing that exists changes.
- **A release page on GitHub for every version:** the tag's pipeline publishes it after the package — the version's
  section of this changelog, where the package is and the changes since the version before. A tag without a section
  here publishes nothing.
- **The platform's shared checks hold the project** (`Platform.Shared.Build`, a global package reference): the .NET
  analyzers as errors, the banned APIs, the reference checks, the audit of vulnerable packages. It builds clean under
  them as it is. Every change is read by gitleaks too — a push's commits, a pull request's: secrets and the platform's
  text rules.
- **The checks run on every push to `main`,** where this repository's changes land: restore, build and the format gate.
  The pipeline ran on pull requests alone, which this repository does not take, so a change was first built by its
  release.

### Changed

- **The pipelines run on a fixed runner image** (`ubuntu-24.04`, moved on deliberately) with the current actions, and
  the format gate runs the analyzers too — it checked whitespace and style only.

### Security

- **Each package is restored from one source only** (`packageSourceMapping` in `nuget.config`): `Platform.Shared.*`
  from the platform's feed, everything else from nuget.org. NuGet took a package from whichever source answered
  first, so the same id and version published on nuget.org could have reached a build (the warning NU1507 said so).
  Nothing in the package changes.

### Dependencies

- **`Platform.Shared.Contracts` 1.30.0** (from 1.6.12), the version every consumer runs: 1.6.12 left the platform's feed
  with its other early packages, and a clean restore took 1.29.0 in its place, saying so only in a warning (NU1603).
  Nothing in this package's events changes.
- **One .NET SDK, pinned by `global.json`** (10.0.404), locally and in CI: the runner image also carries a newer SDK,
  which `dotnet` took without the file — its analyzers differ from the ones a developer runs.

## [1.1.0] - 2026-10-27

### Added

- **`GameService`: per-player realtime game-state push + full finish results (additive, non-breaking).**
  - `GameTurnMadeEvent` now carries `GameType` and `Views` — a per-participant list of
    `GameParticipantView(PlayerId, View)` where `View` is that player's server-filtered projection
    (hidden info already stripped) as structured JSON (`JsonElement` — the game's own view contract,
    not a JSON-encoded string). Notification routes each participant their own slice.
  - `GameSessionFinishedEvent` now carries `Reason` and `Results` — a per-participant list of
    `GameParticipantResult(PlayerId, Standing, Rank, Score)`. `FinalStatus` (the end kind) and
    `ParticipantIds` are unchanged; `Results` is the authoritative per-player outcome.
  - `GameSessionStartedEvent` now carries `GameType` and `Views` — each participant's own view of the
    starting position, so play begins without a round-trip.
  - New `GameSessionRolledBackEvent` (`game-service.game-session-rolled-back`): an admin rollback
    re-opens the session at an earlier step; carries `GameType`, `StepNumber`,
    `CurrentTurnParticipantId` and each participant's `Views` of the restored state.
  - New shared value records `GameParticipantView`, `GameParticipantResult`.

## [1.0.0] - 2026-10-25

### Added

- Initial release: the product's RabbitMQ integration event contracts, extracted out of the generic
  `Platform.Shared.Contracts` library so the shared library stays product-agnostic (only the
  `IntegrationEvent` envelope remains there, consumed as a dependency).
- **ChatService:** `InviteCreatedEvent`, `InviteAcceptedEvent`, `InviteDeclinedEvent`,
  `InviteCancelledEvent`, `InviteExpiredEvent`, `MessageSentEvent`, `SystemBroadcastSentEvent`.
- **GameService:** `GameSessionStartedEvent`, `GameTurnMadeEvent`, `GameSessionFinishedEvent`.
- **IdentityService:** `UserBannedEvent`.
