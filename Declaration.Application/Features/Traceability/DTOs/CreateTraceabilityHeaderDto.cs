// src/Core/Declaration.Application/Features/Traceability/DTOs/CreateTraceabilityHeaderDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class CreateTraceabilityHeaderDto
{
    public int DeclarationId { get; set; }
    public int PersonId { get; set; }
    public string? TerminalsVerification { get; set; }
}
