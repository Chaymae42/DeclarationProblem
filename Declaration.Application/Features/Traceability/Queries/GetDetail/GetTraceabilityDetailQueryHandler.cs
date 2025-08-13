// Queries/GetDetail/GetTraceabilityDetailQueryHandler.cs
using Declaration.Application.Features.Traceability.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetDetail;

public class GetTraceabilityDetailQueryHandler
    : IRequestHandler<GetTraceabilityDetailQuery, TraceabilityDetailDto?>
{
    private readonly ITraceabilityDetailRepository _repo;

    public GetTraceabilityDetailQueryHandler(ITraceabilityDetailRepository repo)
    {
        _repo = repo;
    }

    public async Task<TraceabilityDetailDto?> Handle(GetTraceabilityDetailQuery request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Id, ct);
        if (entity == null) return null;

        return new TraceabilityDetailDto
        {
            Id = entity.Id,
            TraceabilityHeaderId = entity.TraceabilityHeaderId,
            BundlesBefore = entity.BundlesBefore,
            BundlesAfter = entity.BundlesAfter
        };
    }
}
