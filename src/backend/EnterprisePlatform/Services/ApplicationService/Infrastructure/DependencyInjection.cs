using EP.ApplicationService.Application.Queries.GetApplicationEvents;
using EP.ApplicationService.Application.Queries.GetApplications;
using EP.ApplicationService.Domain.Events;
using EP.ApplicationService.Infrastructure.Projections;
using EP.ApplicationService.Infrastructure.ReadModels;
using EP.BuildingBlocks.Domain;
using EP.BuildingBlocks.Infrastructure.Dispatching;
using EP.BuildingBlocks.Infrastructure.EventStore;
using EP.BuildingBlocks.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EP.ApplicationService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServiceInfrastructure(
            this IServiceCollection services,
            string connectionString,
            Action<RabbitMqSettings>? configureRabbitMq = null)
        {
            var eventTypes = new[]
            {
            typeof(ApplicationCreatedEvent),
            typeof(ApplicationSubmittedEvent),
            typeof(ApplicationUnderReviewEvent),
            typeof(ApplicationApprovedEvent),
            typeof(ApplicationRejectedEvent)
        };

            services.AddEventStore(connectionString, eventTypes);

            // Projections
            services.AddDbContext<ProjectionDbContext>(options =>
                options.UseSqlServer(connectionString, sql =>
                    sql.MigrationsHistoryTable("__ProjectionMigrations")));

            services.AddScoped<ApplicationProjectionBuilder>();

            // Read models
            services.AddScoped<IApplicationReadModel, ApplicationReadModel>();
            services.AddScoped<IApplicationEventReadModel, ApplicationEventReadModel>();

            // Event dispatcher
            services.AddScoped<IEventDispatcher, LocalEventDispatcher>();

            // RabbitMQ
            services.AddRabbitMqPublisher(settings =>
            {
                configureRabbitMq?.Invoke(settings);
            });

            return services;
        }
    }
}
