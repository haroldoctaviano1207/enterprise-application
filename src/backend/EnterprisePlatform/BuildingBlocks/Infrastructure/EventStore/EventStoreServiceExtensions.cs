using EP.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EP.BuildingBlocks.Infrastructure.EventStore
{
    public static class EventStoreServiceExtensions
    {
        public static IServiceCollection AddEventStore(
            this IServiceCollection services,
            string connectionString,
            IEnumerable<Type> eventTypes)
        {
            services.AddDbContext<EventStoreDbContext>(options =>
                options.UseSqlServer(connectionString, sql =>
                    sql.MigrationsHistoryTable("__EventStoreMigrations")));

            services.AddSingleton<IEventSerializer>(new EventSerializer(eventTypes));

            services.AddScoped(typeof(IEventStoreRepository<>), typeof(EventStoreRepository<>));

            return services;
        }
    }
}
