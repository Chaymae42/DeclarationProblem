// src/Core/Declaration.Application/Features/Declarations/DTOs/UpdateDeclarationDto.cs
namespace Declaration.Application.Features.Declarations.DTOs;

public class UpdateDeclarationDto
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public int LineId { get; set; }
    public int ProblemId { get; set; }
    public TimeOnly? StartDowntime { get; set; }
    public string? TMPNumber { get; set; }
}
