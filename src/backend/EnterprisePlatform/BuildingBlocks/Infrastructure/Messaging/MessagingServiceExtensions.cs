using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.Messaging
{
    public static class MessagingServiceExtensions
    {
        public static IServiceCollection AddRabbitMqPublisher(
            this IServiceCollection services,
            Action<RabbitMqSettings> configure)
        {
            var settings = new RabbitMqSettings();
            configure(settings);

            services.AddSingleton(settings);
            services.AddSingleton<IMessagePublisher>(new RabbitMqPublisher(settings));

            return services;
        }
    }
}
