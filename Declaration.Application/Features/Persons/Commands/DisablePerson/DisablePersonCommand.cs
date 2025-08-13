// Features/Persons/Commands/DisablePerson/DisablePersonCommand.cs
using MediatR;

namespace Declaration.Application.Features.Persons.Commands.DisablePerson;

public record DisablePersonCommand(int Id) : IRequest<bool>;
