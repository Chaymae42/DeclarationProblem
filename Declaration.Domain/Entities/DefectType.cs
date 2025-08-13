using Declaration.Domain.Common;


namespace Declaration.Domain.Entities;

public class DefectType : BaseEntity
{
    public string Name { get; set; } = default!;

    // Relation avec MaintenanceAction
    public ICollection<MaintenanceAction> MaintenanceActions { get; set; } = new List<MaintenanceAction>();




    public ICollection<DeclarationEntity> Declarations { get; set; } = new List<DeclarationEntity>();

}
