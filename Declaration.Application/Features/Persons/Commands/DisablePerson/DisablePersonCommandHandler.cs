// Features/Persons/Commands/DisablePerson/DisablePersonCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.DisablePerson;

public class DisablePersonCommandHandler : IRequestHandler<DisablePersonCommand, bool>
{
    private readonly IPersonRepository _repo;
    public DisablePersonCommandHandler(IPersonRepository repo) => _repo = repo;

    public async Task<bool> Handle(DisablePersonCommand request, CancellationToken ct)
    {
        if (request.Id <= 0) return false;

        var e = await _repo.GetByIdAsync(request.Id, ct);
        if (e is null) return false;

        e.IsDisabled = true;
        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
