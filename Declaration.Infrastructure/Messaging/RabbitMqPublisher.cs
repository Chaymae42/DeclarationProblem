using System.Text;
using System.Text.Json;
using Declaration.Application.Interfaces;
using Declaration.Domain.Events;
using Declaration.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Declaration.Infrastructure.Messaging
{
    public class RabbitMqPublisher : INotificationPublisher, IDisposable
    {
        private readonly IConnection _conn;
        private readonly IModel _ch;
        private readonly RabbitMqSettings _s;
        private readonly ILogger<RabbitMqPublisher> _logger;

        public RabbitMqPublisher(IOptions<RabbitMqSettings> settings, ILogger<RabbitMqPublisher> logger)
        {
            _s = settings.Value;
            _logger = logger;

            var f = new ConnectionFactory
            {
                HostName = _s.HostName,
                Port = _s.Port,
                UserName = _s.UserName,
                Password = _s.Password,
                VirtualHost = _s.VirtualHost
            };
            _conn = f.CreateConnection();
            _ch = _conn.CreateModel();
            Setup();
        }

        private void Setup()
        {
            _ch.ExchangeDeclare(_s.DeclarationExchange, ExchangeType.Topic, durable: true, autoDelete: false);
            // Les consumers déclareront aussi leurs queues & bindings
        }

        public Task PublishDeclarationCreatedAsync(DeclarationCreatedEvent e, CancellationToken cancellationToken = default)
        => PublishAsync("declaration.created.*", e, cancellationToken);

        public Task PublishDeclarationResolvedAsync(DeclarationResolvedEvent e, CancellationToken cancellationToken = default)
            => PublishAsync("declaration.resolved.*", e, cancellationToken);
        private Task PublishAsync(string routingKey, object @event, CancellationToken cancellationToken)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(@event));
            var props = _ch.CreateBasicProperties();
            props.Persistent = true;
            props.MessageId = Guid.NewGuid().ToString();
            props.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());

            // Exemple: on publie trois messages avec clés spécifiques si tu veux router différemment
            foreach (var rk in new[] { routingKey.Replace("*", "tv"), routingKey.Replace("*", "notification"), routingKey.Replace("*", "maintenance") })
            {
                _ch.BasicPublish(_s.DeclarationExchange, rk, props, body);
            }

            _logger.LogInformation("Published {RoutingKey}", routingKey);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _ch?.Close(); _conn?.Close();
        }
    }
}
