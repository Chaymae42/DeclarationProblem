// Features/Persons/Commands/DisablePerson/DisablePersonCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Features.Persons.Commands.DisablePerson;

public class DisablePersonCommandHandler : IRequestHandler<DisablePersonCommand, bool>
{
    private readonly IPersonRepository _repo;
    private readonly ILogger<DisablePersonCommandHandler> _logger;
    
    public DisablePersonCommandHandler(IPersonRepository repo, ILogger<DisablePersonCommandHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<bool> Handle(DisablePersonCommand request, CancellationToken ct)
    {
        _logger.LogInformation("🔄 HANDLER: Début désactivation personne - ID: {PersonId}", request.Id);
        
        if (request.Id <= 0)
        {
            _logger.LogWarning("❌ HANDLER: ID personne invalide: {PersonId}", request.Id);
            return false;
        }

        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null)
        {
            _logger.LogWarning("❌ HANDLER: Personne introuvable - ID: {PersonId}", request.Id);
            return false;
        }

        _logger.LogInformation("📝 HANDLER: Personne trouvée - ID: {PersonId}, Nom: {FullName}, IsDisabled avant: {IsDisabled}", e.Id, e.FullName, e.IsDisabled);
        
        e.IsDisabled = true;
        await _repo.UpdateAsync(e, ct);
        
        _logger.LogInformation("✅ HANDLER: Personne désactivée avec succès - ID: {PersonId}", request.Id);
        return true;
    }
}
