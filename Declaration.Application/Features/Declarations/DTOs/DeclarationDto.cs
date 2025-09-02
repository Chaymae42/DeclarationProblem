// src/Core/Declaration.Application/Features/Declarations/DTOs/DeclarationDto.cs
namespace Declaration.Application.Features.Declarations.DTOs;

public class DeclarationDto
{
    public int Id { get; set; }
    public DateTime DeclarationDate { get; set; }

    public TimeOnly? StartDowntime { get; set; }
    public string? TMPNumber { get; set; }
    public bool IsDisabled { get; set; }
    
    // Statut de la déclaration
    public int Status { get; set; }

    // FK IDs
    public int PersonId { get; set; }
    public int LineId { get; set; }
    public int ProblemId { get; set; }
    public int? StationId { get; set; }

    // Snapshots
    public string? TeamLeader { get; set; }
    public string? ProblemName { get; set; }

    // Navigation simplifiée
    public string? PersonName { get; set; }
    public string? LineName { get; set; }
    public string? StationName { get; set; }
    public string? Problem { get; set; }
    
    // Propriétés pour l'affichage
    public string? Customer { get; set; }
    public string? NameLine { get; set; }
}
