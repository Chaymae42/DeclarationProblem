using Declaration.Application.Interfaces;           // INotificationPublisher
using Declaration.Domain.Events;                    // DeclarationResolvedEvent
using Declaration.Domain.Interfaces;                // IDeclarationRepository
using MediatR;
using Microsoft.Extensions.Logging;                 // ⭐ AJOUTER pour le logging
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using CustomNotificationPublisher = Declaration.Application.Interfaces.INotificationPublisher;
using MediatrNotificationPublisher = MediatR.INotificationPublisher;

namespace Declaration.Application.Features.Declarations.Commands.ResolveDeclaration
{
    public sealed class ResolveDeclarationCommandHandler
        : IRequestHandler<ResolveDeclarationCommand, bool>
    {
        private readonly IDeclarationRepository _declarations;
        private readonly CustomNotificationPublisher _notificationPublisher;
        private readonly ILogger<ResolveDeclarationCommandHandler> _logger; // ⭐ AJOUTER

        public ResolveDeclarationCommandHandler(
            IDeclarationRepository declarations,
            CustomNotificationPublisher notificationPublisher,
            ILogger<ResolveDeclarationCommandHandler> logger) // ⭐ AJOUTER
        {
            _declarations = declarations;
            _notificationPublisher = notificationPublisher;
            _logger = logger; // ⭐ AJOUTER
        }

        public async Task<bool> Handle(ResolveDeclarationCommand cmd, CancellationToken ct)
        {
            try
            {
                _logger.LogInformation("Début résolution déclaration {DeclarationId} par {ResolvedBy}",
                    cmd.DeclarationId, cmd.ResolvedBy);

                // 1) Charger la déclaration
                var entity = await _declarations.GetByIdAsync(cmd.DeclarationId, ct);
                if (entity is null)
                {
                    _logger.LogWarning("Déclaration {DeclarationId} introuvable", cmd.DeclarationId);
                    return false;
                }

                // ⭐ Vérifier si déjà résolue
                if (entity.IsDisabled)
                {
                    _logger.LogWarning("Déclaration {DeclarationId} déjà résolue", cmd.DeclarationId);
                    return false; // ou return true selon votre logique métier
                }

                // 2) Marquer comme résolue avec informations complètes
                entity.IsDisabled = true; // = "résolue/fermée" dans votre contexte



                // 3) Persister les changements
                await _declarations.UpdateAsync(entity, ct);
                _logger.LogInformation("Déclaration {DeclarationId} marquée comme résolue", cmd.DeclarationId);

                _logger.LogInformation("Déclaration {DeclarationId} marquée comme résolue", cmd.DeclarationId);

                // 4) Publier l'événement vers RabbitMQ (TV -> vert, puis disparition)
                var resolvedEvent = new DeclarationResolvedEvent(
                    declarationId: cmd.DeclarationId,
                    resolvedBy: cmd.ResolvedBy,
                    resolution: cmd.Resolution
                );

                // ⭐ CORRECTION : Retirer le paramètre CancellationToken 
                // car votre interface INotificationPublisher n'en a pas
                await _notificationPublisher.PublishDeclarationResolvedAsync(resolvedEvent);
                _logger.LogInformation("Événement de résolution publié pour déclaration {DeclarationId}", cmd.DeclarationId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la résolution de la déclaration {DeclarationId}", cmd.DeclarationId);

                // ⭐ Selon votre stratégie d'erreur :
                // Option 1 : Rethrow pour que MediatR gère
                throw;

                // Option 2 : Retourner false (décommentez si vous préférez)
                // return false;
            }
        }
    }
}
