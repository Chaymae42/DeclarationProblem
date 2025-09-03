// src/Core/Declaration.Domain/Entities/MaintenanceAction.cs
using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class MaintenanceAction : BaseEntity
{
    public int DeclarationId { get; set; }
    public DeclarationEntity Declaration { get; set; } = default!;

    public int DefectTypeId { get; set; }
    public DefectType DefectType { get; set; } = default!;

    public TimeOnly? RepairTime { get; set; }
    public TimeOnly? EndTime { get; set; }

    public string? TmpNumber { get; set; }
    public string? TmpCode { get; set; }

    public bool? ProbeChanged { get; set; }
    public string? ProblemType { get; set; }
    public string? Cavities { get; set; }
    public string? SonProblemChanged { get; set; }
    public string? Comments { get; set; }
    
    // Champ pour stocker la durée totale en minutes
    public double? TotalMinutes { get; set; }

    public void Close(TimeOnly finishedAt)
    {
        EndTime = finishedAt;
        Touch();
    }


    // ⬇️ durée entre RepairTime et EndTime (gère passage minuit)
    public TimeSpan? GetTotalDuration()
    {
        if (!RepairTime.HasValue || !EndTime.HasValue) return null;
        var start = RepairTime.Value.ToTimeSpan();
        var end = EndTime.Value.ToTimeSpan();
        if (end < start) end += TimeSpan.FromDays(1); // ex: 23:50 → 00:10 (= 20 min)
        return end - start;
    }
}
