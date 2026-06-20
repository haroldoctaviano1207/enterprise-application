Micro-frontends guidance

No Angular frontends were detected in this repository. When adding micro-frontends:
- Use Module Federation for runtime composition (webpack or Nx integration).
- Keep shared libs minimal (routing contracts, UI tokens). Avoid sharing domain models.
- Prefer standalone components and Signals for state inside each micro-frontend.
- Expose a small public API surface (bootstrap component, route mount point).

Routing and composition
- Host application orchestrates top-level routes and authentication; micro-frontends register child routes lazily.
