Testing guidance

Unit tests
- Use xUnit (or the framework already in use). Keep unit tests fast and focused on application and domain logic.
- Mock out infrastructure (IEventStoreRepository, DbContexts, external messaging) using interfaces.

Integration tests
- Run against in-memory or containerized dependencies (Testcontainers for SQL Server / RabbitMQ) in CI.
- Validate projections and event store interactions in integration tests.

End-to-end (E2E)
- Use Cypress or Playwright for frontend E2E (if applicable) and API-level scenarios.

CI practices
- Run unit tests in parallel and fail fast on regressions.
- Run integration tests in a separate job (longer running) and gate releases on passing integration suite.

Test naming and coverage
- Use clear Arrange/Act/Assert structure. Name tests: Method_StateUnderTest_ExpectedBehavior.
- Aim for behavior coverage on domain logic; do not over-focus on implementation coverage.
