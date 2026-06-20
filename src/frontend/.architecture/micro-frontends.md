# Micro Frontends

## Topology
- `platform-shell` acts as host/composition shell.
- `mfe-applications` acts as remote and exposes `./routes`.
- `ui-components` is a shared package consumed by host and remote.

## Federation Contract (Observed)
- Remote exposure key: `./routes`
- Remote route entry (dev metadata): `projects/mfe-applications/src/app/remote-routes.ts`
- Shared singletons include Angular core packages, RxJS, tslib, auth client, and `ui-components`.

## Boundary Model
- Host owns app shell and remote registration.
- Remote owns feature routes (`application-list`, `application-detail`, callback/auth flows observed in built code).
- Shared UI package owns reusable presentational components.

## Operational Guidance
- Keep exposed module keys stable.
- Align shared dependency versions across host/remotes.
- Avoid direct imports across app boundaries.
