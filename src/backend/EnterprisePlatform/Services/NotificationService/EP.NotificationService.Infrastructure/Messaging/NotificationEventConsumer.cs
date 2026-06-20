using EP.BuildingBlocks.Domain.IntegrationEvents;
using EP.BuildingBlocks.Infrastructure.Messaging;
using EP.NotificationService.Application.Commands.IntegrationEventHandlers;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EP.NotificationService.Infrastructure.Messaging
{
    public sealed class NotificationEventConsumer : BackgroundService
    {
        private readonly RabbitMqSettings _settings;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationEventConsumer> _logger;
        private RabbitMqConsumer? _consumer;

        public NotificationEventConsumer(
            RabbitMqSettings settings,
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationEventConsumer> logger)
        {
            _settings = settings;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _consumer = new RabbitMqConsumer(
                _settings,
                queueName: "notification-service",
                routingKeys: new[]
                {
                "applicationsubmitted",
                "applicationapproved",
                "applicationrejected"
                },
                messageHandler: HandleMessageAsync,
                logger: _logger);

            await _consumer.StartAsync(stoppingToken);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task HandleMessageAsync(string eventType, string body)
        {
            using var scope = _scopeFactory.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            switch (eventType)
            {
                case "ApplicationApproved":
                    var approved = JsonSerializer.Deserialize<ApplicationApprovedIntegrationEvent>(body, jsonOptions);
                    if (approved is not null)
                        await mediator.Publish(new ApplicationApprovedNotification(approved));
                    break;

                case "ApplicationRejected":
                    var rejected = JsonSerializer.Deserialize<ApplicationRejectedIntegrationEvent>(body, jsonOptions);
                    if (rejected is not null)
                        await mediator.Publish(new ApplicationRejectedNotification(rejected));
                    break;

                case "ApplicationSubmitted":
                    _logger.LogInformation("Application submitted event received. No notification action configured.");
                    break;

                default:
                    _logger.LogWarning("Unknown event type received: {EventType}", eventType);
                    break;
            }
        }

        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            if (_consumer is not null)
                await _consumer.StopAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }

        public override void Dispose()
        {
            (_consumer as IDisposable)?.Dispose();
            base.Dispose();
        }
    }
}
