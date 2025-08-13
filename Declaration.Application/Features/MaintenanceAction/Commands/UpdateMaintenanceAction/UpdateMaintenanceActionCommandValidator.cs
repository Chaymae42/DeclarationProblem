// src/Core/Declaration.Application/Features/MaintenanceAction/Commands/UpdateMaintenanceAction/UpdateMaintenanceActionCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.MaintenanceAction.Commands.UpdateMaintenanceAction;

public class UpdateMaintenanceActionCommandValidator : AbstractValidator<UpdateMaintenanceActionCommand>
{
    public UpdateMaintenanceActionCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.DefectTypeId).GreaterThan(0);

        RuleFor(x => x.Dto.ProbeChanged)
            .Must(v => v == null || v.Equals("oui", StringComparison.OrdinalIgnoreCase) || v.Equals("non", StringComparison.OrdinalIgnoreCase))
            .WithMessage("ProbeChanged doit être 'oui' ou 'non'.");

        When(x => x.Dto.ProbeChanged != null && x.Dto.ProbeChanged.Equals("oui", StringComparison.OrdinalIgnoreCase), () =>
        {
            RuleFor(x => x.Dto.ProblemType).NotEmpty();
            RuleFor(x => x.Dto.Cavities).NotEmpty();
            RuleFor(x => x.Dto.SonProblemChanged).NotEmpty();
            RuleFor(x => x.Dto.Comments).NotEmpty();
        });

        RuleFor(x => x.Dto.TmpNumber).MaximumLength(50);
        RuleFor(x => x.Dto.TmpCode).MaximumLength(50);
    }
}
