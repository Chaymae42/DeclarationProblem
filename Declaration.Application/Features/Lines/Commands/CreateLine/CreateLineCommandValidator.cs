// Features/Lines/Commands/CreateLine/CreateLineCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Lines.Commands.CreateLine;

public class CreateLineCommandValidator : AbstractValidator<CreateLineCommand>
{
    public CreateLineCommandValidator()
    {
        RuleFor(x => x.Dto.NameLine).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Dto.TeamLeader).MaximumLength(100);
        RuleFor(x => x.Dto.Customer).MaximumLength(100);
    }
}
