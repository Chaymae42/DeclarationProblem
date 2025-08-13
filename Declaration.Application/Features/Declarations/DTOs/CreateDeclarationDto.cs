// src/Core/Declaration.Application/Features/Declarations/DTOs/CreateDeclarationDto.cs
namespace Declaration.Application.Features.Declarations.DTOs;

public class CreateDeclarationDto
{
    public int PersonId { get; set; }       // matricule saisi
    public int LineId { get; set; }
    public int ProblemId { get; set; }

    public TimeOnly? StartDowntime { get; set; }
    public string? TMPNumber { get; set; }
}
