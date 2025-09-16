namespace Declaration.Application.Features.Projets.DTOs;

public class ProjetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public bool IsDisabled { get; set; }
}
