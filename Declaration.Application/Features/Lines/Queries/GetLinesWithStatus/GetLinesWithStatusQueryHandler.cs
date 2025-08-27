using MediatR;
using Declaration.Application.Features.Lines.DTOs;
using Declaration.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Declaration.Application.Features.Lines.Queries.GetLinesWithStatus;

public class GetLinesWithStatusQueryHandler : IRequestHandler<GetLinesWithStatusQuery, List<LineWithStatusDto>>
{
    private readonly ILineRepository _lineRepository;
    private readonly IDeclarationRepository _declarationRepository;
    private readonly ILogger<GetLinesWithStatusQueryHandler> _logger;

    public GetLinesWithStatusQueryHandler(
        ILineRepository lineRepository,
        IDeclarationRepository declarationRepository,
        ILogger<GetLinesWithStatusQueryHandler> logger)
    {
        _lineRepository = lineRepository;
        _declarationRepository = declarationRepository;
        _logger = logger;
    }

    public async Task<List<LineWithStatusDto>> Handle(GetLinesWithStatusQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Récupération des lignes avec leur statut");
            
            var lines = await _lineRepository.ListAsync();
            var result = new List<LineWithStatusDto>();
            
            foreach (var line in lines)
            {
                // Récupérer les déclarations pour cette ligne
                var declarations = await _declarationRepository.GetByLineAsync(line.Id);
                
                var lineWithStatus = new LineWithStatusDto
                {
                    Id = line.Id,
                    NameLine = line.NameLine,
                    Customer = line.Customer,
                    TeamLeader = line.TeamLeader,
                    
                    // Calculer le statut
                    Status = CalculateLineStatus(declarations),
                    
                    // Compteurs
                    TotalDeclarations = declarations.Count,
                    ActiveDeclarations = declarations.Count(d => d.Status != 0),
                    ResolvedDeclarations = declarations.Count(d => d.Status == 0)
                };
                
                // Dernière déclaration
                var lastDeclaration = declarations
                    .OrderByDescending(d => d.DeclarationDate)
                    .FirstOrDefault();
                    
                if (lastDeclaration != null)
                {
                    lineWithStatus.LastDeclarationDate = lastDeclaration.DeclarationDate;
                    lineWithStatus.LastProblemName = lastDeclaration.ProblemName;
                    lineWithStatus.LastTmpNumber = lastDeclaration.TMPNumber;
                }
                
                // Définir le texte et l'icône du statut
                SetStatusDisplay(lineWithStatus);
                
                result.Add(lineWithStatus);
            }
            
            _logger.LogInformation("Récupération terminée: {Count} lignes trouvées", result.Count);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des lignes avec statut");
            throw;
        }
    }
    
    private int CalculateLineStatus(IEnumerable<Declaration.Domain.Entities.DeclarationEntity> declarations)
    {
        var activeDeclarations = declarations.Where(d => d.Status != 0);
        
        if (!activeDeclarations.Any())
            return 0; // OK - Aucune déclaration active
        
        // Si il y a des déclarations en maintenance (statut 2), la ligne est en maintenance
        if (activeDeclarations.Any(d => d.Status == 2))
            return 2; // En maintenance
        
        // Sinon, la ligne a des déclarations actives
        return 1; // Déclaré
    }
    
    private void SetStatusDisplay(LineWithStatusDto line)
    {
        switch (line.Status)
        {
            case 0: // OK
                line.StatusText = "✅ Ligne OK";
                line.StatusIcon = "✅";
                line.StatusColor = "success";
                break;
            case 1: // Déclaré
                line.StatusText = "🚨 Problème déclaré";
                line.StatusIcon = "🚨";
                line.StatusColor = "danger";
                break;
            case 2: // En maintenance
                line.StatusText = "🔧 En maintenance";
                line.StatusIcon = "🔧";
                line.StatusColor = "warning";
                break;
            default:
                line.StatusText = "❓ Statut inconnu";
                line.StatusIcon = "❓";
                line.StatusColor = "secondary";
                break;
        }
    }
}
