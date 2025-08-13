// src/Core/Declaration.Application/Features/Traceability/Common/TraceabilityService.cs
using Declaration.Application.Features.Traceability.DTOs;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Features.Traceability.Common;

public class TraceabilityService : ITraceabilityService
{
    private readonly ITraceabilityHeaderRepository _headers;
    private readonly ITraceabilityDetailRepository _details;

    public TraceabilityService(ITraceabilityHeaderRepository headers, ITraceabilityDetailRepository details)
    {
        _headers = headers;
        _details = details;
    }

    public async Task<TraceabilityHeaderDto> CreateHeaderAsync(CreateTraceabilityHeaderDto dto, CancellationToken ct = default)
    {
        var entity = new TraceabilityHeader
        {
            DeclarationId = dto.DeclarationId,
            PersonId = dto.PersonId,
            TerminalsVerification = dto.TerminalsVerification
        };
        await _headers.AddAsync(entity, ct);

        return new TraceabilityHeaderDto
        {
            Id = entity.Id,
            DeclarationId = entity.DeclarationId,
            PersonId = entity.PersonId,
            TerminalsVerification = entity.TerminalsVerification
        };
    }

    public async Task<TraceabilityDetailDto> AddDetailAsync(CreateTraceabilityDetailDto dto, CancellationToken ct = default)
    {
        var d = new TraceabilityDetail
        {
            TraceabilityHeaderId = dto.TraceabilityHeaderId,
            BundlesBefore = dto.BundlesBefore,
            BundlesAfter = dto.BundlesAfter
        };
        await _details.AddAsync(d, ct);

        return new TraceabilityDetailDto
        {
            Id = d.Id,
            TraceabilityHeaderId = d.TraceabilityHeaderId,
            BundlesBefore = d.BundlesBefore,
            BundlesAfter = d.BundlesAfter
        };
    }

    public async Task<TraceabilityHeaderDto?> GetHeaderWithDetailsAsync(int id, CancellationToken ct = default)
    {
        var h = await _headers.GetByIdAsync(id, ct);
        if (h is null) return null;

        var dto = new TraceabilityHeaderDto
        {
            Id = h.Id,
            DeclarationId = h.DeclarationId,
            PersonId = h.PersonId,
            TerminalsVerification = h.TerminalsVerification
        };

        var list = await _details.ListAsync(x => x.TraceabilityHeaderId == h.Id, ct);
        dto.Details = list.Select(x => new TraceabilityDetailDto
        {
            Id = x.Id,
            TraceabilityHeaderId = x.TraceabilityHeaderId,
            BundlesBefore = x.BundlesBefore,
            BundlesAfter = x.BundlesAfter
        }).ToList();

        return dto;
    }
}
