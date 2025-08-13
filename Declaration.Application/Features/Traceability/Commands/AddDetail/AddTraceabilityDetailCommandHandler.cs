// src/Core/Declaration.Application/Features/Traceability/Commands/AddDetail/AddTraceabilityDetailCommandHandler.cs
using System;
using System.Threading;
using System.Threading.Tasks;
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.AddDetail;

public class AddTraceabilityDetailCommandHandler
    : IRequestHandler<AddTraceabilityDetailCommand, int>
{
    private readonly ITraceabilityDetailRepository _repo;
    private readonly ITraceabilityHeaderRepository _headers;

    public AddTraceabilityDetailCommandHandler(
        ITraceabilityDetailRepository repo,
        ITraceabilityHeaderRepository headers)
    {
        _repo = repo;
        _headers = headers;
    }

    public async Task<int> Handle(AddTraceabilityDetailCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        _ = await _headers.GetByIdAsync(d.TraceabilityHeaderId, ct)
            ?? throw new Exception($"TraceabilityHeader introuvable: {d.TraceabilityHeaderId}");

        var entity = new TraceabilityDetail
        {
            TraceabilityHeaderId = d.TraceabilityHeaderId,
            BundlesBefore = d.BundlesBefore?.Trim(),
            BundlesAfter = d.BundlesAfter?.Trim()
        };

        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}
