// src/Core/Declaration.Domain/Entities/Declaration.cs
using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class DeclarationEntity : BaseEntity
{
   
    public DateTime DeclarationDate { get; private set; } = DateTime.UtcNow;
    public TimeOnly? StartDowntime { get; set; }
    public string? TMPNumber { get; set; }
    public bool IsDisabled { get; set; } = false;

    // 0 = Déclaration faite, 1 = En maintenance, 2 = En cours de qualité, 3 = Résolution terminée
    public int Status { get; set; } = 0;

    // FKs
    public int PersonId { get; set; }
    public int LineId { get; set; }
    public int ProblemId { get; set; }
    public int? StationId { get; set; }


    // Snapshots
    public string? TeamLeader { get; set; } 
    public string? ProblemName { get; set; }
    

    // Navigations
    // public Person Person { get; set; } = default!; // SUPPRIMÉ - pas de relation FK vers Person
    public Line Line { get; set; } = default!;
    public Problem Problem { get; set; } = default!;
    public Station? Station { get; set; }
    

    public ICollection<MaintenanceAction> Actions { get; set; } = new List<MaintenanceAction>();
    public ICollection<TraceabilityHeader> TraceabilityHeaders { get; set; } = new List<TraceabilityHeader>();
}
