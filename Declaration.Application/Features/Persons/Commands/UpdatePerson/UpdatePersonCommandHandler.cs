// Features/Persons/Commands/UpdatePerson/UpdatePersonCommandHandler.cs
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.UpdatePerson;

public class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand, bool>
{
    private readonly IPersonRepository _repo;
    public UpdatePersonCommandHandler(IPersonRepository repo) => _repo = repo;

    public async Task<bool> Handle(UpdatePersonCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var e = await _repo.GetByIdAsync(dto.Id, ct);
        if (e is null || e.IsDisabled) return false;

        e.FullName = dto.FullName.Trim();
        e.Role = dto.Role.Trim();

        await _repo.UpdateAsync(e, ct);
        return true;
    }
}
