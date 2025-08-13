// Features/Persons/Commands/CreatePerson/CreatePersonCommandHandler.cs
using Declaration.Domain.Entities;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.CreatePerson;

public class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, int>
{
    private readonly IPersonRepository _repo;
    public CreatePersonCommandHandler(IPersonRepository repo) => _repo = repo;

    public async Task<int> Handle(CreatePersonCommand request, CancellationToken ct)
    {
        var d = request.Dto;

        // on n’écrase pas l’Id : il vient du client
        var entity = new Person
        {
            Id = d.Id,
            FullName = d.FullName.Trim(),
            Role = d.Role.Trim(),
            IsDisabled = false
        };

        await _repo.AddAsync(entity, ct);
        return entity.Id;
    }
}
