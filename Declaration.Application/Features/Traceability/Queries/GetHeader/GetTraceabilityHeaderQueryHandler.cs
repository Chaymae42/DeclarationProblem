// src/Core/Declaration.Application/Features/Traceability/Queries/GetHeader/GetTraceabilityHeaderQueryHandler.cs
using Declaration.Application.Features.Traceability.Common;
using Declaration.Application.Features.Traceability.DTOs;
using MediatR;

namespace Declaration.Application.Features.Traceability.Queries.GetHeader;

public class GetTraceabilityHeaderQueryHandler
    : IRequestHandler<GetTraceabilityHeaderQuery, TraceabilityHeaderDto?>
{
    private readonly ITraceabilityService _service;
    public GetTraceabilityHeaderQueryHandler(ITraceabilityService service) => _service = service;

    public Task<TraceabilityHeaderDto?> Handle(GetTraceabilityHeaderQuery request, CancellationToken ct)
        => _service.GetHeaderWithDetailsAsync(request.Id, ct);
}
