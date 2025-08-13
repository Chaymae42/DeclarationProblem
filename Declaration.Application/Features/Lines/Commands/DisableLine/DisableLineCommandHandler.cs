// Application/Features/Lines/Commands/DisableLine/DisableLineCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.DisableLine;

public class DisableLineCommandHandler : IRequestHandler<DisableLineCommand, bool>
{
    private readonly ILineRepository _repo;
    public DisableLineCommandHandler(ILineRepository repo) => _repo = repo;

    public async Task<bool> Handle(DisableLineCommand request, CancellationToken ct)
    {
        if (request.Id <= 0) return false;

        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null) return false;

        e.IsDisabled = true;
        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
