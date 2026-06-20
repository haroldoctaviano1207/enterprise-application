Security guidance

Secrets
- Do not store secrets in source. Use environment variables, user-secrets for local development, and a secret manager for CI/CD.

Authentication/Authorization
- Keep Jwt/OIDC configuration in appsettings and override with environment-specific values in CI/CD.
- Use strict token validation in production (ValidateIssuer = true, ValidateAudience = true, RequireHttpsMetadata = true).

Transport and encryption
- Enable TLS for all external communication in production.

Dependency vetting
- Add a dependency review step in PRs. Avoid adding new third-party packages without a security justification.

Logging and PII
- Avoid logging PII (names, emails) at Info level. Redact or mask sensitive fields.

CI checks
- Add secret scanning and static analyzers to CI: truffleHog, GitLeaks, or similar.
