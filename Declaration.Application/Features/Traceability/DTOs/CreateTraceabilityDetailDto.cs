// src/Core/Declaration.Application/Features/Traceability/DTOs/CreateTraceabilityDetailDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class CreateTraceabilityDetailDto
{
    public int TraceabilityHeaderId { get; set; }
    public string? BundlesBefore { get; set; }
    public string? BundlesAfter { get; set; }
}
