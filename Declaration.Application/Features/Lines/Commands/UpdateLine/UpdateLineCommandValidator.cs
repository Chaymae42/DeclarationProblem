// Features/Lines/Commands/UpdateLine/UpdateLineCommandValidator.cs
using FluentValidation;

namespace Declaration.Application.Features.Lines.Commands.UpdateLine;

public class UpdateLineCommandValidator : AbstractValidator<UpdateLineCommand>
{
    public UpdateLineCommandValidator()
    {
        RuleFor(x => x.Dto.Id).GreaterThan(0);
        RuleFor(x => x.Dto.NameLine).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Dto.TeamLeader).MaximumLength(100);
        RuleFor(x => x.Dto.Customer).MaximumLength(100);
    }
}
