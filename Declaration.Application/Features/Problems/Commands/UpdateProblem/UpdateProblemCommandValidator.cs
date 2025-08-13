// src/Core/Declaration.Application/Features/Problems/Commands/UpdateProblem/UpdateProblemCommandValidator.cs
using Declaration.Application.Features.Problems.DTOs;
using FluentValidation;

namespace Declaration.Application.Features.Problems.Commands.UpdateProblem;

public class UpdateProblemCommandValidator : AbstractValidator<UpdateProblemDto>
{
    public UpdateProblemCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NameProb)
            .NotEmpty().WithMessage("Le nom du problème est requis.")
            .MaximumLength(150);
    }
}
