// src/Core/Declaration.Application/Features/Declarations/Commands/CreateDeclaration/CreateDeclarationCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Declarations.Commands.CreateDeclaration;

public class CreateDeclarationCommandValidator : AbstractValidator<CreateDeclarationCommand>
{
    public CreateDeclarationCommandValidator()
    {
        // Matricule obligatoire
        RuleFor(x => x.Dto.PersonId)
            .GreaterThan(0).WithMessage("Le matricule de l'opérateur est requis.");

        // Ligne obligatoire
        RuleFor(x => x.Dto.LineId)
            .GreaterThan(0).WithMessage("La ligne est requise.");

        // Problème obligatoire
        RuleFor(x => x.Dto.ProblemId)
            .GreaterThan(0).WithMessage("Le problème est requis.");

        // Heur de début arrêt non vide
       // RuleFor(x => x.Dto.StartDowntime)
             // .NotEmpty().WithMessage("L'heure de début d'arrêt est requise.");

        // Numéro TMP optionnel mais positif
        RuleFor(x => x.Dto.TMPNumber)
      .MaximumLength(50) 
      .When(x => !string.IsNullOrWhiteSpace(x.Dto.TMPNumber));


    }
}
