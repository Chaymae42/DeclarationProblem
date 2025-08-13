// src/Core/Declaration.Application/Features/Traceability/Commands/UpdateDetail/UpdateTraceabilityDetailCommandHandler.cs
using System.Threading;
using System.Threading.Tasks;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.UpdateDetail;

public class UpdateTraceabilityDetailCommandHandler
    : IRequestHandler<UpdateTraceabilityDetailCommand, bool>
{
    private readonly ITraceabilityDetailRepository _details;

    public UpdateTraceabilityDetailCommandHandler(ITraceabilityDetailRepository details)
        => _details = details;

    public async Task<bool> Handle(UpdateTraceabilityDetailCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        var entity = await _details.GetByIdAsync(d.Id, ct);
        if (entity is null) return false;

        entity.BundlesBefore = d.BundlesBefore?.Trim();
        entity.BundlesAfter = d.BundlesAfter?.Trim();

        await _details.UpdateAsync(entity, ct);
        return true;
    }
}
