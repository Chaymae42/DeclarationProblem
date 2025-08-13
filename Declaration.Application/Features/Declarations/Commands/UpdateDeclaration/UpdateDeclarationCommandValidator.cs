// Commands/UpdateDeclaration/UpdateDeclarationCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Declarations.Commands.UpdateDeclaration;

public class UpdateDeclarationCommandValidator : AbstractValidator<UpdateDeclarationCommand>
{
    public UpdateDeclarationCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.PersonId).GreaterThan(0);
        RuleFor(x => x.Dto.LineId).GreaterThan(0);
        RuleFor(x => x.Dto.ProblemId).GreaterThan(0);
        RuleFor(x => x.Dto.StartDowntime).NotEmpty();
        RuleFor(x => x.Dto.TMPNumber)
             .MaximumLength(50) 
             .When(x => !string.IsNullOrWhiteSpace(x.Dto.TMPNumber));


    }

}
