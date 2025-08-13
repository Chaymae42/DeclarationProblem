// src/Core/Declaration.Application/Features/Traceability/Commands/CreateHeader/CreateTraceabilityHeaderCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Traceability.Commands.CreateHeader;

public class CreateTraceabilityHeaderCommandValidator : AbstractValidator<CreateTraceabilityHeaderCommand>
{
    public CreateTraceabilityHeaderCommandValidator()
    {
        var allowedValues = new[] { "oui", "non" };

        RuleFor(x => x.Dto.TerminalsVerification)
            .NotEmpty().WithMessage("La vérification des terminaux est obligatoire.")
            .Must(v => allowedValues.Contains(v.ToLower()))
            .WithMessage("Le champ 'Vérification terminaux' doit être 'oui' ou 'non'.");
    }
}
