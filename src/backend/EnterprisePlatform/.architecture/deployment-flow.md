Deployment flow

Environments
- Development: run services locally via dotnet run or docker-compose. Use developer Keycloak and local RabbitMQ/SQL instances.
- Staging: deploy container images to a staging cluster and run integration tests against deployed services.
- Production: deploy to AKS or equivalent with secrets injected via a secret manager.

Deployment steps
1. Build and run tests in CI.
2. Build container images and push with immutable tags.
3. Apply database migrations (EventStore and Projection DB) in a controlled order.
4. Deploy services with rolling updates.
5. Run smoke tests and enable traffic.

Rollback
- Keep DB migrations reversible or perform compatibility-safe deployments (read model migrations separate from event-store changes).
