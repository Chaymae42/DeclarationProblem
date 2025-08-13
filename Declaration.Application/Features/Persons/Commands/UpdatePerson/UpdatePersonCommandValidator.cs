// Features/Persons/Commands/UpdatePerson/UpdatePersonCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Persons.Commands.UpdatePerson;

public class UpdatePersonCommandValidator : AbstractValidator<UpdatePersonCommand>
{
    public UpdatePersonCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Dto.Role).NotEmpty().MaximumLength(50);
    }
}
