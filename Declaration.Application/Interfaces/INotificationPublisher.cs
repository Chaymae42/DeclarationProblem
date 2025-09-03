namespace Declaration.Application.Interfaces
{
    using System.Threading;
    using System.Threading.Tasks;
    using Declaration.Domain.Events;

    public interface INotificationPublisher
    {
        Task PublishDeclarationCreatedAsync(DeclarationCreatedEvent createdEvent, CancellationToken cancellationToken = default);
        Task PublishDeclarationResolvedAsync(DeclarationResolvedEvent resolvedEvent, CancellationToken cancellationToken = default);
    }
}
