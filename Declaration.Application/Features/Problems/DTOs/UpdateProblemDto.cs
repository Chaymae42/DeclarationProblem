// src/Core/Declaration.Application/Features/Problems/DTOs/UpdateProblemDto.cs
namespace Declaration.Application.Features.Problems.DTOs;

public class UpdateProblemDto
{
    public int Id { get; set; }
    public string NameProb { get; set; } = default!;
}
