// Features/Persons/Commands/CreatePerson/CreatePersonCommand.cs
using Declaration.Application.Features.Persons.DTOs;
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.CreatePerson;

public record CreatePersonCommand(CreatePersonDto Dto) : IRequest<int>;   // retourne l'Id (matricule)
