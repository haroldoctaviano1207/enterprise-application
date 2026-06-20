System overview

This repository contains a .NET microservice platform following Clean Architecture and Event Sourcing patterns. Key services:
- ApplicationService: domain, commands, projections, API.
- NotificationService: consumes integration events and sends notifications.
- Gateway: reverse proxy (YARP) for front-end traffic and centralized auth.
- BuildingBlocks: shared domain, infrastructure (event store, messaging, auth helpers).

High level flow
- Commands received by ApplicationService -> produce domain events persisted to EventStore.
- Event dispatcher publishes integration events to RabbitMQ for other services (NotificationService) and local projections.
- ProjectionDbContext maintains read models for queries.
