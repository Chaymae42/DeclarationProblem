// src/Core/Declaration.Domain/Entities/Problem.cs
using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class Problem : BaseEntity
{
    public string NameProb { get; set; } = default!;
    public bool IsDisabled { get; set; } = false;
    public ICollection<DeclarationEntity> Declarations { get; set; } = new List<DeclarationEntity>();
}
