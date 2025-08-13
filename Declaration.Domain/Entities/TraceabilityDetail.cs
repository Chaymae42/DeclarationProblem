// src/Core/Declaration.Domain/Entities/TraceabilityDetail.cs
using Declaration.Domain.Common;

namespace Declaration.Domain.Entities;

public class TraceabilityDetail : BaseEntity
{
    public int TraceabilityHeaderId { get; set; }
    public TraceabilityHeader TraceabilityHeader { get; set; } = default!;

    public string? BundlesBefore { get; set; }
    public string? BundlesAfter { get; set; }
}
