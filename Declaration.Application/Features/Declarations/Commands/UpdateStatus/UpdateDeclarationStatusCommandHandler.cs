using MediatR;
using Declaration.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Features.Declarations.Commands.UpdateStatus;

public class UpdateDeclarationStatusCommandHandler : IRequestHandler<UpdateDeclarationStatusCommand, bool>
{
    private readonly IDeclarationRepository _declarationRepository;
    private readonly ILogger<UpdateDeclarationStatusCommandHandler> _logger;

    public UpdateDeclarationStatusCommandHandler(
        IDeclarationRepository declarationRepository,
        ILogger<UpdateDeclarationStatusCommandHandler> logger)
    {
        _declarationRepository = declarationRepository;
        _logger = logger;
    }

    public async Task<bool> Handle(UpdateDeclarationStatusCommand request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Mise à jour du statut de la déclaration {DeclarationId} vers {Status}", 
                request.DeclarationId, request.Status);

            var declaration = await _declarationRepository.GetByIdAsync(request.DeclarationId);
            if (declaration == null)
            {
                _logger.LogWarning("Déclaration {DeclarationId} non trouvée", request.DeclarationId);
                return false;
            }

            // Mettre à jour le statut
            declaration.Status = request.Status;
            
            // Si le statut passe à 0 (résolu), enregistrer la date de résolution
            if (request.Status == 0)
            {
                // Ajouter une propriété ResolvedAt si nécessaire
                _logger.LogInformation("Déclaration {DeclarationId} marquée comme résolue", request.DeclarationId);
            }

            await _declarationRepository.UpdateAsync(declaration);
            
            _logger.LogInformation("Statut de la déclaration {DeclarationId} mis à jour avec succès vers {Status}", 
                request.DeclarationId, request.Status);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du statut de la déclaration {DeclarationId}", 
                request.DeclarationId);
            throw;
        }
    }
}
