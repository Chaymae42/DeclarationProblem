using Declaration.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Features.Projets.Commands.DisableProjet;

public class DisableProjetCommandHandler : IRequestHandler<DisableProjetCommand, bool>
{
    private readonly IProjetRepository _repo;
    private readonly ILogger<DisableProjetCommandHandler> _logger;
    
    public DisableProjetCommandHandler(IProjetRepository repo, ILogger<DisableProjetCommandHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<bool> Handle(DisableProjetCommand request, CancellationToken ct)
    {
        _logger.LogInformation("🔄 HANDLER: Début désactivation projet - ID: {ProjetId}", request.Id);
        
        if (request.Id <= 0)
        {
            _logger.LogWarning("❌ HANDLER: ID projet invalide: {ProjetId}", request.Id);
            return false;
        }

        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null)
        {
            _logger.LogWarning("❌ HANDLER: Projet introuvable - ID: {ProjetId}", request.Id);
            return false;
        }

        _logger.LogInformation("📝 HANDLER: Projet trouvé - ID: {ProjetId}, Nom: {Name}, IsDisabled avant: {IsDisabled}", e.Id, e.Name, e.IsDisabled);
        
        e.IsDisabled = true;
        await _repo.UpdateAsync(e, ct);
        
        _logger.LogInformation("✅ HANDLER: Projet désactivé avec succès - ID: {ProjetId}", request.Id);
        return true;
    }
}