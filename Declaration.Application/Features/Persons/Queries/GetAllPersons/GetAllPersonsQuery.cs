// Features/Persons/Queries/GetAllPersons/GetAllPersonsQuery.cs
using System.Collections.Generic;
using Declaration.Application.Features.Persons.DTOs;
using MediatR;

namespace Declaration.Application.Features.Persons.Queries.GetAllPersons;

public record GetAllPersonsQuery(bool IncludeDisabled = false) : IRequest<List<PersonDto>>;
