# Coding Standards Instructions

## General
- Favor clarity over cleverness.
- Keep functions/components focused and small.
- Avoid introducing dependencies without clear justification.

## TypeScript
- Use strict typing; avoid `any` unless unavoidable and documented.
- Model domain contracts with interfaces/types close to usage boundaries.
- Prefer immutable update patterns for state.

## Naming
- Components: PascalCase class names, kebab-case selectors.
- Files: kebab-case.
- Route constants: uppercase snake case only for global exported constants.
- Keep naming aligned with observed patterns like `application-list`, `application-detail`, `remote-routes`.

## Styling
- Keep styles component-scoped unless truly global.
- Prefer design tokens/variables where available.
- Avoid one-off utility sprawl.

## Documentation
- Document intent for non-obvious behavior.
- For architecture-impacting changes, add/adjust docs under `.architecture/`.
