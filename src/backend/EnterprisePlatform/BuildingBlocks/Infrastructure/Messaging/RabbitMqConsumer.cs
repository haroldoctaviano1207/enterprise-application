using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EP.BuildingBlocks.Infrastructure.Messaging
{
    public sealed class RabbitMqConsumer : IMessageConsumer, IDisposable
    {
        private readonly RabbitMqSettings _settings;
        private readonly string _queueName;
        private readonly string[] _routingKeys;
        private readonly Func<string, string, Task> _messageHandler;
        private readonly ILogger _logger;
        private IConnection? _connection;
        private IModel? _channel;

        public RabbitMqConsumer(
            RabbitMqSettings settings,
            string queueName,
            string[] routingKeys,
            Func<string, string, Task> messageHandler,
            ILogger logger)
        {
            _settings = settings;
            _queueName = queueName;
            _routingKeys = routingKeys;
            _messageHandler = messageHandler;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken ct = default)
        {
            var factory = new ConnectionFactory
            {
                HostName = _settings.HostName,
                Port = _settings.Port,
                UserName = _settings.UserName,
                Password = _settings.Password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(
                exchange: _settings.ExchangeName,
                type: _settings.ExchangeType,
                durable: true,
                autoDelete: false);

            _channel.QueueDeclare(
                queue: _queueName,
                durable: true,
                exclusive: false,
                autoDelete: false);

            foreach (var routingKey in _routingKeys)
            {
                _channel.QueueBind(
                    queue: _queueName,
                    exchange: _settings.ExchangeName,
                    routingKey: routingKey);
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (_, ea) =>
            {
                try
                {
                    var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var eventType = ea.BasicProperties.Headers?.ContainsKey("event-type") == true
                        ? Encoding.UTF8.GetString((byte[])ea.BasicProperties.Headers["event-type"])
                        : "unknown";

                    _logger.LogInformation("Received message: {EventType} on queue {Queue}", eventType, _queueName);

                    await _messageHandler(eventType, body);

                    _channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message from queue {Queue}", _queueName);
                    _channel.BasicNack(ea.DeliveryTag, false, true); // Requeue
                }
            };

            _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

            _logger.LogInformation("Started consuming from queue: {Queue}", _queueName);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken ct = default)
        {
            _channel?.Close();
            _connection?.Close();
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
