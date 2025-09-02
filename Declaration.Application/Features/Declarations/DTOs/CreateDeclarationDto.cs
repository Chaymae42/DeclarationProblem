// src/Core/Declaration.Application/Features/Declarations/DTOs/CreateDeclarationDto.cs
namespace Declaration.Application.Features.Declarations.DTOs;

/// <summary>
/// DTO pour créer une nouvelle déclaration
/// </summary>
public class CreateDeclarationDto
{
    /// <summary>
    /// ID de la personne (matricule). Utilisez les IDs retournés par l'API /api/Persons
    /// </summary>
    /// <example>1</example>
    public int PersonId { get; set; }       // matricule saisi
    
    /// <summary>
    /// ID de la ligne de production. Utilisez les IDs retournés par l'API /api/Lines
    /// </summary>
    /// <example>1</example>
    public int LineId { get; set; }
    
    /// <summary>
    /// ID de la station. Utilisez les IDs retournés par l'API /api/Stations
    /// </summary>
    /// <example>1</example>
    public int StationId { get; set; }
    
    /// <summary>
    /// ID du problème rencontré. Utilisez les IDs retournés par l'API /api/Problems
    /// </summary>
    /// <example>1</example>
    public int ProblemId { get; set; }

    // StartDowntime est automatique - pas besoin de le recevoir du frontend
    // public string? StartDowntime { get; set; }  // Supprimé car automatique
    
    /// <summary>
    /// Numéro TMP (optionnel)
    /// </summary>
    /// <example>TMP001</example>
    public string? TmpNumber { get; set; }  // Nom harmonisé avec le frontend
}
