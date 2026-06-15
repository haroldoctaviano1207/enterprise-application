using EP.ApplicationService.Domain.Events;
using EP.BuildingBlocks.Infrastructure.EventStore;
using Microsoft.Extensions.DependencyInjection;

namespace EP.BuildingBlocks.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServiceInfrastructure(
            this IServiceCollection services,
            string connectionString)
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

            return services;
        }
    }
}
