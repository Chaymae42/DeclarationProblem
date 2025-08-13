namespace Declaration.Domain.Entities;

public class Person
{
    // Matricule fourni par l'utilisateur
    public int Id { get; set; }

    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;

    public bool IsDisabled { get; set; } = false;

    // Relation 1:N
    public ICollection<DeclarationEntity> Declarations { get; set; } = new List<DeclarationEntity>();
}
