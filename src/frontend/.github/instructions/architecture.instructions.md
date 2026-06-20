# Architecture Instructions

## Objective
Maintain a modular Angular micro frontend architecture with strict boundaries and explicit runtime composition.

## Current Topology (Observed)
- Host: `platform-shell`
- Remote: `mfe-applications` exposing `./routes`
- Shared UI package: `ui-components`

## Rules
- Keep feature ownership inside each MFE.
- Host may compose remote routes; remotes must not import host internals.
- Shared code goes to `ui-components` (or dedicated shared libs), not copied across MFEs.
- Routing contracts between host and remotes must be explicit and version-aware.
- Prefer contract-first integration: typed DTOs and stable route/module exposure keys.

## Federation
- Treat `remoteEntry.json` and import maps as runtime contracts.
- Keep shared Angular packages singleton + strictVersion aligned.
- Validate compatibility after dependency upgrades.

## Change Checklist
- Does this change cross a boundary?
- Is there an existing shared package for this concern?
- Does it alter remote exposure keys, host route mapping, or auth flow?
