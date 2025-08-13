// Features/Persons/Commands/UpdatePerson/UpdatePersonCommand.cs
using Declaration.Application.Features.Persons.DTOs;
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.UpdatePerson;

public record UpdatePersonCommand(PersonDto Dto) : IRequest<bool>;
