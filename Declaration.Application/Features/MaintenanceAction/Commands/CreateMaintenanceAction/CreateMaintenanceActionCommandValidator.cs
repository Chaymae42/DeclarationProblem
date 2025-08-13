// src/Core/Declaration.Application/Features/MaintenanceAction/Commands/CreateMaintenanceAction/CreateMaintenanceActionCommandValidator.cs
using FluentValidation;
using System;


namespace Declaration.Application.Features.MaintenanceAction.Commands.CreateMaintenanceAction;

public class CreateMaintenanceActionCommandValidator : AbstractValidator<CreateMaintenanceActionCommand>
{
    public CreateMaintenanceActionCommandValidator()
    {
        // --- VALIDATIONS DES IDENTIFIANTS ---
        RuleFor(x => x.Dto.DeclarationId)
            .GreaterThan(0)
            .WithMessage("L'identifiant de la déclaration est obligatoire.");

        RuleFor(x => x.Dto.DefectTypeId)
            .GreaterThan(0)
            .WithMessage("Le type de défaut est obligatoire.");

        // --- VALIDATION DU CHAMP "PROBECHANGED" ---
        var allowedValues = new[] { "oui", "non" };
        RuleFor(x => x.Dto.ProbeChanged)
            // La valeur doit être soit null, soit "oui", soit "non" (insensible à la casse)
            .Must(v => v == null || allowedValues.Contains(v, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Le champ 'Sonde changée ?' doit être 'oui', 'non', ou laissé vide.");

        // --- VALIDATIONS CONDITIONNELLES ---
        // Les règles suivantes ne s'appliquent QUE SI ProbeChanged est "oui"
        When(x => string.Equals(x.Dto.ProbeChanged, "oui", StringComparison.OrdinalIgnoreCase), () => 
        {
            RuleFor(x => x.Dto.ProblemType)
                .NotEmpty().WithMessage("Le type de problème est obligatoire lorsque la sonde a été changée.");

            RuleFor(x => x.Dto.Cavities)
                .NotEmpty().WithMessage("Le champ 'Cavités' est obligatoire lorsque la sonde a été changée.");

            RuleFor(x => x.Dto.SonProblemChanged)
                .NotEmpty().WithMessage("Le champ 'Son problème changé ?' est obligatoire lorsque la sonde a été changée.");

            RuleFor(x => x.Dto.Comments)
                .NotEmpty().WithMessage("Un commentaire est obligatoire lorsque la sonde a été changée.");
        });

        // --- VALIDATIONS DE LONGUEUR ---
        RuleFor(x => x.Dto.TmpNumber)
            .MaximumLength(50)
            .WithMessage("Le numéro TMP ne peut pas dépasser 50 caractères.");

        RuleFor(x => x.Dto.TmpCode)
            .MaximumLength(50)
            .WithMessage("Le code TMP ne peut pas dépasser 50 caractères.");
    }
}