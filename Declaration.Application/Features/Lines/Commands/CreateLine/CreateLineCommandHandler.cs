// Features/Lines/Commands/CreateLine/CreateLineCommandHandler.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Features.Lines.Commands.CreateLine;

public class CreateLineCommandHandler : IRequestHandler<CreateLineCommand, int>
{
    private readonly ILineRepository _repo;
    private readonly ILogger<CreateLineCommandHandler> _logger;
    
    public CreateLineCommandHandler(ILineRepository repo, ILogger<CreateLineCommandHandler> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<int> Handle(CreateLineCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        
        // ----- ÉTAPE 1 : LOGGUER CE QUE L'API REÇOIT (LE PLUS IMPORTANT) -----
        _logger.LogInformation("API: Requête CreateLine reçue. Données: Customer='{Customer}', NameLine='{NameLine}', TeamLeader='{TeamLeader}'", 
            dto.Customer, dto.NameLine, dto.TeamLeader);

        // ----- ÉTAPE 2 : LE MAPPING CORRECT VERS L'ENTITÉ DE LA BASE DE DONNÉES -----
        var entity = new Line
        {
            NameLine = dto.NameLine?.Trim() ?? string.Empty,
            TeamLeader = dto.TeamLeader?.Trim(),
            Customer = dto.Customer?.Trim()
        };
        
        _logger.LogInformation("API: Entité créée - NameLine='{NameLine}', Customer='{Customer}', TeamLeader='{TeamLeader}'", 
            entity.NameLine, entity.Customer, entity.TeamLeader);

        // ----- ÉTAPE 3 : AJOUTER ET SAUVEGARDER AVEC GESTION D'ERREUR -----
        try
        {
            await _repo.AddAsync(entity, ct);
            _logger.LogInformation("API: Ligne #{Id} créée avec succès.", entity.Id);
            return entity.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API ERREUR: Impossible de sauvegarder la ligne. Erreur: {ErrorMessage}", ex.Message);
            throw;
        }
    }
}
