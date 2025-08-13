// src/Core/Declaration.Application/Features/Traceability/DTOs/TraceabilityHeaderDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class TraceabilityHeaderDto
{
    public int Id { get; set; }
    public int DeclarationId { get; set; }
    public int PersonId { get; set; }
    public string? TerminalsVerification { get; set; }
    public List<TraceabilityDetailDto> Details { get; set; } = new();
}
