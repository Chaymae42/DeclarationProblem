// Queries/GetAllDetails/GetAllTraceabilityDetailsQueryHandler.cs
using Declaration.Application.Features.Traceability.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetAllDetails;

public class GetAllTraceabilityDetailsQueryHandler
    : IRequestHandler<GetAllTraceabilityDetailsQuery, List<TraceabilityDetailDto>>
{
    private readonly ITraceabilityDetailRepository _repo;

    public GetAllTraceabilityDetailsQueryHandler(ITraceabilityDetailRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<TraceabilityDetailDto>> Handle(GetAllTraceabilityDetailsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        return list.Select(entity => new TraceabilityDetailDto
        {
            Id = entity.Id,
            TraceabilityHeaderId = entity.TraceabilityHeaderId,
            BundlesBefore = entity.BundlesBefore,
            BundlesAfter = entity.BundlesAfter
        }).ToList();
    }
}
