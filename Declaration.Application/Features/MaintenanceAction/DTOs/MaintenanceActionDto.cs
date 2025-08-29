// src/Core/Declaration.Application/Features/MaintenanceAction/DTOs/MaintenanceActionDto.cs
namespace Declaration.Application.Features.MaintenanceAction.DTOs;

public class MaintenanceActionDto
{
    public int Id { get; set; }
    public int DeclarationId { get; set; }
    public int DefectTypeId { get; set; }

    // LES CHAMPS MANQUANTS SONT ICI
    public string? TmpNumber { get; set; }
    public string? TmpCode { get; set; }
    public TimeSpan? RepairTime { get; set; } // Utiliser TimeSpan? pour la compatibilité avec l'API client
    public TimeSpan? EndTime { get; set; }   // Utiliser TimeSpan? pour la compatibilité avec l'API client
    public bool? ProbeChanged { get; set; } // Utiliser bool? est plus robuste
    public string? ProblemType { get; set; }
    public string? Cavities { get; set; }
    public string? SonProblemChanged { get; set; }
    public string? Comments { get; set; }
    
    // NOUVELLE PROPRIÉTÉ : TotalMinutes calculé côté serveur
    public double? TotalMinutes { get; set; }
}
