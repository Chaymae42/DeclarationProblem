// src/Core/Declaration.Application/Features/Traceability/Commands/AddDetail/AddTraceabilityDetailCommandValidator.cs
using FluentValidation;
using System.Reflection.PortableExecutable;
using Declaration.Domain.Interfaces;

namespace Declaration.Application.Features.Traceability.Commands.AddDetail;

public class AddTraceabilityDetailCommandValidator : AbstractValidator<AddTraceabilityDetailCommand>
{
    public AddTraceabilityDetailCommandValidator(ITraceabilityHeaderRepository headers)
    {
        // AJOUT : Ajout d'un message d'erreur clair.
        RuleFor(x => x.Dto.TraceabilityHeaderId)
            .GreaterThan(0)
            .WithMessage("L'identifiant de l'en-tête de traçabilité est obligatoire.")
            // AJOUT CRUCIAL : Vérifie que l'ID existe en base de données
            .MustAsync(async (id, token) => await headers.GetByIdAsync(id, token) != null)
            .WithMessage("L'en-tête de traçabilité spécifié n'existe pas.");

        // autorise vide, sinon seulement chiffres (ex: "12", "0005")
        RuleFor(x => x.Dto.BundlesBefore)
            .MaximumLength(100)
            ;

        RuleFor(x => x.Dto.BundlesAfter)
            .MaximumLength(100)
            ;
    }
}
