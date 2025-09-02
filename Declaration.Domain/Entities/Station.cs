using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class Station : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsDisabled { get; set; } = false;

    public ICollection<DeclarationEntity> Declarations { get; set; } = new List<DeclarationEntity>();

}
