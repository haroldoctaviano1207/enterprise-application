# Testing Instructions

## Baseline
- Run available workspace test task first: `npm test`.
- Keep tests deterministic and isolated from real network/auth providers.

## Unit Tests
- Validate component behavior, not implementation details.
- For signal-driven state, assert visible output/state transitions.
- For OnPush components, verify updates through public APIs/events.

## Routing and Federation Tests
- Validate route guards and callback handling.
- Validate remote route loading contracts (exposed keys and fallback behavior).
- Include failure-path tests for unavailable remotes where feasible.

## Coverage Priorities
- Auth guards and callback flow.
- Feature route composition.
- Shared UI component interaction contracts.

## Framework Detection Note
- Current checkout does not include full source config, so runner-specific setup (Karma/Jest/Vitest) must be confirmed before adding runner-specific files.
