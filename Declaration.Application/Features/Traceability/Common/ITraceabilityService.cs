// src/Core/Declaration.Application/Features/Traceability/Common/ITraceabilityService.cs
using Declaration.Application.Features.Traceability.DTOs;

namespace Declaration.Application.Features.Traceability.Common;

public interface ITraceabilityService
{
    Task<TraceabilityHeaderDto> CreateHeaderAsync(CreateTraceabilityHeaderDto dto, CancellationToken ct = default);
    Task<TraceabilityDetailDto> AddDetailAsync(CreateTraceabilityDetailDto dto, CancellationToken ct = default);
    Task<TraceabilityHeaderDto?> GetHeaderWithDetailsAsync(int id, CancellationToken ct = default);
}
