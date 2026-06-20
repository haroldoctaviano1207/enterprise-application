# Dependency Map

## Core Runtime Dependencies (Observed)
- `@angular/core` 22.0.1 (shared singleton, strict version)
- `@angular/common` 22.0.1
- `@angular/router` 22.0.1
- `@angular/forms` 22.0.1
- `rxjs` 7.8.2
- `angular-auth-oidc-client` 21.0.2
- `ui-components` 0.0.1

## Logical Graph
- `platform-shell` -> shared angular/rxjs/auth/ui-components
- `mfe-applications` -> shared angular/rxjs/auth/ui-components
- `mfe-applications` exposes `./routes` to host

## Source of Truth Files
- `dist/platform-shell/browser/remoteEntry.json`
- `dist/mfe-applications/browser/remoteEntry.json`
- `dist/ui-components/package.json`

## Gaps
- Full source-level dependency manifests are not present in this checkout.
- CI lockfile and workspace-level package manifest are not visible.
