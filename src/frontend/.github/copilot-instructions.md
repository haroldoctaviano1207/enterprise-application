# Copilot Instructions - Enterprise Platform Frontend

## Scope
- These instructions apply to the frontend workspace rooted at `src/frontend`.
- Do not modify generated artifacts in `dist/` or cached files in `.angular/cache/`.
- Treat this repo as an Angular micro frontend system using native federation.

## Repository Facts (Observed)
- Angular version: 22.x (`dist/ui-components/README.md`, federation metadata in `dist/*/browser/remoteEntry.json`).
- Applications visible via artifacts: `platform-shell` (host) and `mfe-applications` (remote).
- Shared library visible via artifacts: `ui-components`.
- Federation runtime: `@angular-architects/native-federation` (build metadata and cache deps).
- Runtime API gateway proxy: `/api` via `nginx.conf` to `gateway:8080`.

## Source Availability Constraint
- The current checkout primarily contains build outputs (`dist/`) plus VS Code task config.
- If source files are missing, do not invent code structure. Derive architecture from available artifacts and call out uncertainty.

## Engineering Defaults
- Prefer standalone components/directives/pipes.
- Prefer Signals for local and shared UI state.
- Treat OnPush as the baseline change detection strategy (Angular 22 default).
- Use Angular control flow syntax (`@if`, `@for`, `@switch`) for new templates.
- Keep micro frontend boundaries strict: no direct cross-remote imports.

## Boundaries
- `platform-shell` owns composition, navigation shell concerns, remote registration, and cross-MFE bootstrapping.
- `mfe-applications` owns its feature routes and feature-specific domain APIs.
- `ui-components` contains reusable presentational components and typed contracts.

## Build and Validation Commands
- Preferred quick loops from workspace tasks:
  - `npm start`
  - `npm test`
- Verified build commands from prior repository validation:
  - `npx ng build mfe-applications`
  - `npx ng build platform-shell`

## Testing Guidance
- Keep tests close to source and focused on behavior.
- For component tests, validate signal-driven updates and OnPush-compatible patterns.
- For integration tests, verify route composition and remote loading failure behavior.

## Security and Reliability
- Never hardcode secrets, tokens, issuer URLs, or credentials.
- Preserve auth guard and callback route flows.
- Validate remote and API URL changes for production safety.
- Avoid introducing unnecessary dependencies.

## Output Style for AI Changes
- Be explicit about assumptions and evidence source files.
- If architecture is inferred from build output, mark findings as inferred.
- Propose minimal, reversible changes and include test impact.
