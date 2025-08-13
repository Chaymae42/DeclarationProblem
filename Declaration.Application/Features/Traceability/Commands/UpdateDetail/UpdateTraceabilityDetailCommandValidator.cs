// src/Core/Declaration.Application/Features/Traceability/Commands/UpdateDetail/UpdateTraceabilityDetailCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Traceability.Commands.UpdateDetail;

public class UpdateTraceabilityDetailCommandValidator : AbstractValidator<UpdateTraceabilityDetailCommand>
{
    public UpdateTraceabilityDetailCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);


        RuleFor(x => x.Dto.BundlesBefore)
            .MaximumLength(100);

        RuleFor(x => x.Dto.BundlesAfter)
            .MaximumLength(100);
    }
}
