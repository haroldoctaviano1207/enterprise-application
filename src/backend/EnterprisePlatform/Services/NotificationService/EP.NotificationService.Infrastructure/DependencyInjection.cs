using EP.BuildingBlocks.Domain.Interfaces;
using EP.BuildingBlocks.Infrastructure.Messaging;
using EP.NotificationService.Application.Commands.SendNotification;
using EP.NotificationService.Infrastructure.Messaging;
using EP.NotificationService.Infrastructure.Persistence;
using EP.NotificationService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EP.NotificationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationInfrastructure(
        this IServiceCollection services,
        string connectionString,
        Action<RabbitMqSettings>? configureRabbitMq = null)
    {
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationSender, ConsoleNotificationSender>();

        // RabbitMQ consumer
        var rabbitSettings = new RabbitMqSettings();
        configureRabbitMq?.Invoke(rabbitSettings);
        services.AddSingleton(rabbitSettings);
        services.AddHostedService<NotificationEventConsumer>();

        return services;
    }
}