# Angular Instructions

## Framework Baseline
- Target Angular 22+ conventions.
- Prefer standalone APIs over NgModules for new code (standalone is default in Angular 22).
- Use Signals for local state and derived state.
- Assume OnPush behavior as the default in Angular 22.

## Component Patterns
- Use `input()`/`output()` signal-style component APIs where appropriate.
- Keep smart/container logic thin; move reusable UI into shared components.
- Use typed forms when forms are non-trivial.

## Template Patterns
- Prefer `@if`, `@for`, `@switch` over legacy structural directives for new templates.
- Use stable `track` expressions for repeaters.
- Keep templates declarative; move imperative logic to component methods/services.

## Routing
- Use lazy route loading for feature boundaries.
- Keep route trees shallow and feature-scoped.
- Guard auth-sensitive routes consistently.

## Performance
- Avoid unbounded subscriptions in components.
- Prefer signal updates and pure derivations over manual change detector triggering.
