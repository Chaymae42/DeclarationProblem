// src/Core/Declaration.Application/Features/Traceability/DTOs/UpdateTraceabilityDetailDto.cs
namespace Declaration.Application.Features.Traceability.DTOs;

public class UpdateTraceabilityDetailDto
{
    public int Id { get; set; }
    public string? BundlesBefore { get; set; }
    public string? BundlesAfter { get; set; }
}
