// src/Core/Declaration.Application/Features/Traceability/Queries/GetAllHeaders/GetAllTraceabilityHeadersQueryHandler.cs
using Declaration.Application.Features.Traceability.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetAllHeaders;

public class GetAllTraceabilityHeadersQueryHandler
    : IRequestHandler<GetAllTraceabilityHeadersQuery, List<TraceabilityHeaderDto>>
{
    private readonly ITraceabilityHeaderRepository _headers;
    public GetAllTraceabilityHeadersQueryHandler(ITraceabilityHeaderRepository headers) => _headers = headers;

    public async Task<List<TraceabilityHeaderDto>> Handle(GetAllTraceabilityHeadersQuery request, CancellationToken ct)
    {
        var list = await _headers.ListAsync(ct);
        return list.Select(h => new TraceabilityHeaderDto
        {
            Id = h.Id,
            DeclarationId = h.DeclarationId,
            PersonId = h.PersonId,
            TerminalsVerification = h.TerminalsVerification
        }).ToList();
    }
}
