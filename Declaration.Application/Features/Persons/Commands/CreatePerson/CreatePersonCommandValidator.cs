// Features/Persons/Commands/CreatePerson/CreatePersonCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Persons.Commands.CreatePerson;

public class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
{
    public CreatePersonCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0).WithMessage("Le matricule (Id) est requis.");
        RuleFor(x => x.Dto.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Dto.Role).NotEmpty().MaximumLength(50);
    }
}
