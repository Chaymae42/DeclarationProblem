// Features/Persons/Queries/GetPerson/GetPersonQueryHandler.cs
using Declaration.Application.Features.Persons.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Persons.Queries.GetPerson;

public class GetPersonQueryHandler : IRequestHandler<GetPersonQuery, PersonDto?>
{
    private readonly IPersonRepository _repo;
    public GetPersonQueryHandler(IPersonRepository repo) => _repo = repo;

    public async Task<PersonDto?> Handle(GetPersonQuery request, CancellationToken ct)
    {
        var e = await _repo.GetByIdAsync(request.Id, ct);
        return e is null ? null : new PersonDto
        {
            Id = e.Id,
            FullName = e.FullName,
            Role = e.Role
        };
    }
}
