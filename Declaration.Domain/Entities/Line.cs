using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class Line : BaseEntity
{
    public string NameLine { get; set; } = default!;
    public string? TeamLeader { get; set; }
    public string? Customer { get; set; }


    public bool IsDisabled { get; set; } = false;


    // Relation avec Declaration
    public ICollection<DeclarationEntity> Declarations { get; set; } = new List<DeclarationEntity>();
}
