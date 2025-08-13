using Declaration.Application.Features.DefectTypes.DTOs;
using FluentValidation;

namespace Declaration.Application.Features.DefectTypes.Commands.CreateDefectType;

public class CreateDefectTypeCommandValidator : AbstractValidator<CreateDefectTypeDto>
{
    public CreateDefectTypeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Le nom du type de défaut est requis.")
            .MaximumLength(150);
    }
}
