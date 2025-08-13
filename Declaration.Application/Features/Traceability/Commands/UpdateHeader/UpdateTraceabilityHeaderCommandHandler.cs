// src/Core/Declaration.Application/Features/Traceability/Commands/UpdateHeader/UpdateTraceabilityHeaderCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Traceability.Commands.UpdateHeader;

public class UpdateTraceabilityHeaderCommandHandler
    : IRequestHandler<UpdateTraceabilityHeaderCommand, bool>
{
    private readonly ITraceabilityHeaderRepository _repo;

    public UpdateTraceabilityHeaderCommandHandler(ITraceabilityHeaderRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> Handle(UpdateTraceabilityHeaderCommand request, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(request.Dto.Id, ct);
        if (entity is null) return false;

        entity.PersonId = request.Dto.PersonId;
        entity.TerminalsVerification = request.Dto.TerminalsVerification;

        await _repo.UpdateAsync(entity, ct);
        return true;
    }
}
