// Features/Persons/Queries/GetAllPersons/GetAllPersonsQueryHandler.cs
using System.Linq;
using Declaration.Application.Features.Persons.DTOs;
using Declaration.Domain.Interfaces;
using MediatR;

namespace Declaration.Application.Features.Persons.Queries.GetAllPersons;

public class GetAllPersonsQueryHandler : IRequestHandler<GetAllPersonsQuery, List<PersonDto>>
{
    private readonly IPersonRepository _repo;
    public GetAllPersonsQueryHandler(IPersonRepository repo) => _repo = repo;

    public async Task<List<PersonDto>> Handle(GetAllPersonsQuery request, CancellationToken ct)
    {
        var list = await _repo.ListAsync(ct);
        if (!request.IncludeDisabled)
            list = list.Where(p => !p.IsDisabled).ToList();

        return list.Select(e => new PersonDto
        {
            Id = e.Id,
            FullName = e.FullName,
            Role = e.Role
        }).ToList();
    }
}
