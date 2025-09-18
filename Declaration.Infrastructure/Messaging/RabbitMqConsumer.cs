using System.Text;
using System.Text.Json;
using Declaration.Application.Interfaces;
using Declaration.Domain.Events;
using Declaration.Infrastructure.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Declaration.Infrastructure.Messaging
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly RabbitMqSettings _s;
        private readonly ILogger<RabbitMqConsumer> _logger;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        private IConnection? _conn;
        private IModel? _ch;

        public RabbitMqConsumer(
            IOptions<RabbitMqSettings> settings,
            ILogger<RabbitMqConsumer> logger,
            IServiceScopeFactory serviceScopeFactory)
        {
            _s = settings.Value;
            _logger = logger;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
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

            // Topologie (idempotente)
            _ch.ExchangeDeclare(_s.DeclarationExchange, ExchangeType.Topic, durable: true, autoDelete: false);

            _ch.QueueDeclare(_s.TVQueue, durable: true, exclusive: false, autoDelete: false);
            _ch.QueueBind(_s.TVQueue, _s.DeclarationExchange, "declaration.*.tv");

            _ch.QueueDeclare(_s.NotificationQueue, durable: true, exclusive: false, autoDelete: false);
            _ch.QueueBind(_s.NotificationQueue, _s.DeclarationExchange, "declaration.*.notification");

            _ch.QueueDeclare(_s.MaintenanceQueue, durable: true, exclusive: false, autoDelete: false);
            _ch.QueueBind(_s.MaintenanceQueue, _s.DeclarationExchange, "declaration.*.maintenance");

            _ch.BasicQos(0, 16, false);

            StartOneConsumer(_s.TVQueue);
            StartOneConsumer(_s.NotificationQueue);
            StartOneConsumer(_s.MaintenanceQueue);

            _logger.LogInformation("RabbitMQ consumer started");
            return Task.CompletedTask;
        }

        private void StartOneConsumer(string queue)
        {
            var c = new EventingBasicConsumer(_ch);
            c.Received += async (_, ea) =>
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
                var broadcaster = scope.ServiceProvider.GetRequiredService<INotificationBroadcaster>();

                try
                {
                    var json = Encoding.UTF8.GetString(ea.Body.ToArray());
                    var rk = ea.RoutingKey;

                    if (rk.StartsWith("declaration.created"))
                    {
                        var e = JsonSerializer.Deserialize<DeclarationCreatedEvent>(json)!;

                        // Persistance notification (optionnel)
                        await notificationService.CreateNotificationAsync(new()
                        {
                            DeclarationId = e.DeclarationId,
                            Title = "🚨 Nouvelle Déclaration",
                            Message = $"Problème {e.ProblemName} sur ligne {e.LineId}",
                            Priority = e.Priority,
                            Channel = Domain.Enums.NotificationChannel.All,
                            CreatedBy = e.TeamLeader
                        });

                        // TV: rouge
                        await broadcaster.BroadcastNewAsync(new
                        {
                            id = e.DeclarationId,
                            title = "🚨 Nouvelle alerte",
                            message = $"Problème {e.ProblemName} (Ligne {e.LineId})",
                            occurredAt = e.CreatedAt
                        });
                    }
                    else if (rk.StartsWith("declaration.resolved"))
                    {
                        var e = JsonSerializer.Deserialize<DeclarationResolvedEvent>(json)!;

                        // TV: vert puis disparition (géré côté client)
                        await broadcaster.BroadcastResolvedAsync(new
                        {
                            incidentId = e.DeclarationId,
                            resolvedAt = e.ResolvedAt,
                            resolvedBy = e.ResolvedBy
                        });
                    }

                    _ch!.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error consuming {Queue}", queue);
                    _ch!.BasicNack(ea.DeliveryTag, false, true);
                }
            };

            _ch!.BasicConsume(queue, autoAck: false, c);
        }

        public override void Dispose()
        {
            _ch?.Close(); _conn?.Close();
            base.Dispose();
        }
    }
}
