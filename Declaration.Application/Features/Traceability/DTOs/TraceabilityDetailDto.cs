// src/Core/Declaration.Application/Features/Traceability/DTOs/TraceabilityDetailDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class TraceabilityDetailDto
{
    public int Id { get; set; }
    public int TraceabilityHeaderId { get; set; }
    public string? BundlesBefore { get; set; }
    public string? BundlesAfter { get; set; }
}
