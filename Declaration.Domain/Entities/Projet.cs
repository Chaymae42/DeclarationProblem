namespace Declaration.Domain.Entities;

public class Projet
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public bool IsDisabled { get; set; } = false;
}
