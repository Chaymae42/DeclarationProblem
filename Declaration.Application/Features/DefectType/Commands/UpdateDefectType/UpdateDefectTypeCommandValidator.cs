using Declaration.Application.Features.DefectTypes.DTOs;
using FluentValidation;

namespace Declaration.Application.Features.DefectTypes.Commands.UpdateDefectType;

public class UpdateDefectTypeCommandValidator : AbstractValidator<DefectTypeDto>
{
    public UpdateDefectTypeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Le nom du type de défaut est requis.")
            .MaximumLength(150);
    }
}
