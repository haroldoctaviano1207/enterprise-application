# System Overview

## Context
This frontend workspace is an Angular 22 micro frontend system with a host shell and at least one remote.

## Observed Components
- Host application: `platform-shell`
- Remote application: `mfe-applications`
- Shared UI library: `ui-components`
- Gateway-facing frontend proxy: `nginx.conf` routes `/api` to `gateway:8080`

## Runtime Composition
- Native federation runtime metadata is present in built outputs.
- Host and remote publish `remoteEntry.json` and `importmap.json` artifacts.

## Evidence Sources
- `dist/platform-shell/browser/remoteEntry.json`
- `dist/mfe-applications/browser/remoteEntry.json`
- `dist/ui-components/package.json`
- `nginx.conf`

## Current Limitation
The checked-in source for applications/libraries is not fully present in this checkout. This document is based on observable artifacts and prior validated repository notes.
