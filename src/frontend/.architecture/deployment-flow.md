# Deployment Flow

## High-Level Flow
1. Build host and remote artifacts.
2. Publish static browser bundles and federation metadata.
3. Serve via NGINX/static hosting.
4. Route API traffic through `/api` proxy to gateway.

## Observed Runtime Behavior
- SPA fallback is enabled via `try_files ... /index.html`.
- API requests are proxied to `http://gateway:8080/api/`.
- Federation metadata is emitted as `remoteEntry.json` and `importmap.json`.

## Suggested Release Gates
- Build both host and remotes in the same pipeline stage.
- Validate shared dependency compatibility before promotion.
- Smoke-test auth callback and remote route loading.

## Current Gap
No CI/CD workflow files are visible in this checkout; the above reflects inferred flow from runtime artifacts and NGINX config.
