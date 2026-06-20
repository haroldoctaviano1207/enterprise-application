# Security Instructions

## Secrets and Credentials
- Never commit secrets, tokens, private keys, or credentials.
- Use environment-specific secure configuration providers.

## Auth and Session
- Preserve OIDC guard/callback flows.
- Any auth configuration change must include threat and rollback notes.

## API Access
- Keep browser-to-backend traffic through configured gateway/proxy boundaries.
- Validate CORS, auth headers, and error handling when touching API integrations.

## Federation and Supply Chain
- Do not load arbitrary remote scripts/modules.
- Keep shared dependency versions aligned and strict.
- Avoid unnecessary package additions and pin where required by policy.

## Logging and Privacy
- Do not log sensitive PII, tokens, or authorization headers.
- Sanitize errors surfaced to users.
