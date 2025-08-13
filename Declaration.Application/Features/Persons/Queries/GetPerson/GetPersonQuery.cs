// Features/Persons/Queries/GetPerson/GetPersonQuery.cs
using Declaration.Application.Features.Persons.DTOs;
using MediatR;

namespace Declaration.Application.Features.Persons.Queries.GetPerson;

public record GetPersonQuery(int Id) : IRequest<PersonDto?>;
