// src/Core/Declaration.Application/Features/Traceability/DTOs/UpdateTraceabilityHeaderDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class UpdateTraceabilityHeaderDto
{
    public int Id { get; set; }
    public string? TerminalsVerification { get; set; }
    public int PersonId { get; set; }
}
