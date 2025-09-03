// src/Core/Declaration.Application/Features/MaintenanceAction/Queries/GetAllMaintenanceActions/GetAllMaintenanceActionsQueryHandler.cs
using MediatR;
using Declaration.Application.Features.MaintenanceAction.DTOs;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetAllMaintenanceActions;

public class GetAllMaintenanceActionsQueryHandler
    : IRequestHandler<GetAllMaintenanceActionsQuery, List<MaintenanceActionDto>>
{
    private readonly IMaintenanceActionRepository _repo;

    public GetAllMaintenanceActionsQueryHandler(IMaintenanceActionRepository repo) => _repo = repo;

    public async Task<List<MaintenanceActionDto>> Handle(GetAllMaintenanceActionsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        Console.WriteLine($"🔍 API: Récupération de {list.Count} actions de maintenance depuis la base");
        
        var result = new List<MaintenanceActionDto>(list.Count);

        foreach (var e in list)
        {
            Console.WriteLine($"🔍 API: Entité {e.Id} - TmpNumber: '{e.TmpNumber}', TmpCode: '{e.TmpCode}', Cavities: '{e.Cavities}'");
            
            // ---- C'EST ICI LA CORRECTION ---- 
            // On calcule la durée ici, sur le serveur
            double? totalMinutes = null;
            if (e.RepairTime.HasValue && e.EndTime.HasValue)
            {
                var start = e.RepairTime.Value.ToTimeSpan();
                var end = e.EndTime.Value.ToTimeSpan();
                if (end < start) end += TimeSpan.FromDays(1);
                totalMinutes = (end - start).TotalMinutes;
            }

            // On retourne le DTO complet avec TOUTES les propriétés
            result.Add(new MaintenanceActionDto
            {
                Id = e.Id,
                DeclarationId = e.DeclarationId,
                DefectTypeId = e.DefectTypeId,
                
                // --- ASSUREZ-VOUS QUE CES LIGNES SONT BIEN PRÉSENTES ---
                TmpNumber = e.TmpNumber,
                TmpCode = e.TmpCode,
                RepairTime = e.RepairTime?.ToTimeSpan(), // Conversion TimeOnly -> TimeSpan
                EndTime = e.EndTime?.ToTimeSpan(),       // Conversion TimeOnly -> TimeSpan
                TotalMinutes = totalMinutes,             // On envoie le total calculé
                ProbeChanged = e.ProbeChanged,
                ProblemType = e.ProblemType,
                Cavities = e.Cavities,
                SonProblemChanged = e.SonProblemChanged,
                Comments = e.Comments
            });
        }

        Console.WriteLine($"🔍 API: Mapping terminé, {result.Count} DTOs créés");
        return result;
    }
}
