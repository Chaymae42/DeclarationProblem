// src/Core/Declaration.Application/Features/MaintenanceAction/DTOs/CreateMaintenanceActionDto.cs
namespace Declaration.Application.Features.MaintenanceAction.DTOs;

public class CreateMaintenanceActionDto
{
    public int DeclarationId { get; set; }
    public int DefectTypeId { get; set; }

    public TimeOnly? RepairTime { get; set; }
    public TimeOnly? EndTime { get; set; }

    public string? TmpNumber { get; set; }
    public string? TmpCode { get; set; }

    // "oui" / "non"
    public string? ProbeChanged { get; set; }


    public string? ProblemType { get; set; }
    public string? Cavities { get; set; }
    public string? SonProblemChanged { get; set; }
    public string? Comments { get; set; }
    
    // Durée totale en minutes
    public double? TotalMinutes { get; set; }
}
