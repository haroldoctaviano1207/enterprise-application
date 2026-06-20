Dependency map

Backend projects and dependencies (high level):
- Services/ApplicationService -> depends on BuildingBlocks.Domain, BuildingBlocks.Infrastructure, ApplicationService.Infrastructure
- Services/NotificationService -> depends on BuildingBlocks.Domain, BuildingBlocks.Infrastructure
- BuildingBlocks.Infrastructure -> provides EventStore, Messaging, Auth helpers
- EP.Gateway -> reverse proxy (no direct domain deps)

Messaging dependencies:
- ApplicationService publishes integration events to RabbitMQ
- NotificationService consumes messages from RabbitMQ queues
