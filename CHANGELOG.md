# Changelog

All notable changes to `TurnBasedGame.Contracts` are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.0.0] - 2026-10-25

### Added

- Initial release: the product's RabbitMQ integration event contracts, extracted out of the generic
  `Platform.Shared.Contracts` library so the shared library stays product-agnostic (only the
  `IntegrationEvent` envelope remains there, consumed as a dependency).
- **ChatService:** `InviteCreatedEvent`, `InviteAcceptedEvent`, `InviteDeclinedEvent`,
  `InviteCancelledEvent`, `InviteExpiredEvent`, `MessageSentEvent`, `SystemBroadcastSentEvent`.
- **GameService:** `GameSessionStartedEvent`, `GameTurnMadeEvent`, `GameSessionFinishedEvent`.
- **IdentityService:** `UserBannedEvent`.
