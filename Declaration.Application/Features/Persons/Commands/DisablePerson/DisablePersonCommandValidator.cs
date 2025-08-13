// Features/Persons/Commands/DisablePerson/DisablePersonCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Persons.Commands.DisablePerson;

public class DisablePersonCommandValidator : AbstractValidator<DisablePersonCommand>
{
    public DisablePersonCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
