// src/Core/Declaration.Application/Features/MaintenanceAction/Commands/CloseMaintenanceAction/CloseMaintenanceActionCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.MaintenanceAction.Commands.CloseMaintenanceAction;

public class CloseMaintenanceActionCommandValidator : AbstractValidator<CloseMaintenanceActionCommand>
{
    public CloseMaintenanceActionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id est requis.");
    }
}
