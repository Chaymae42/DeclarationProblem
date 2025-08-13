// src/Core/Declaration.Domain/Entities/TraceabilityHeader.cs
using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class TraceabilityHeader : BaseEntity
{
    public int DeclarationId { get; set; }
    public DeclarationEntity Declaration { get; set; } = default!;

    public string? TerminalsVerification { get; set; } // "oui" ou "non"

    // Matricule utilisateur (Person.Id est saisi par l'utilisateur)
    public int PersonId { get; set; }
    public Person Person { get; set; } = default!;

    public ICollection<TraceabilityDetail> Details { get; set; } = new List<TraceabilityDetail>();
}
