// src/Core/Declaration.Application/Features/Declarations/DTOs/CreateDeclarationDto.cs
namespace Declaration.Application.Features.Declarations.DTOs;

public class CreateDeclarationDto
{
    public int PersonId { get; set; }       // matricule saisi
    public int LineId { get; set; }
    public int ProblemId { get; set; }

    // StartDowntime est automatique - pas besoin de le recevoir du frontend
    // public string? StartDowntime { get; set; }  // Supprimé car automatique
    
    public string? TmpNumber { get; set; }  // Nom harmonisé avec le frontend
}
