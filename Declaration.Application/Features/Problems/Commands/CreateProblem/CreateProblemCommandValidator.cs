// src/Core/Declaration.Application/Features/Problems/Commands/CreateProblem/CreateProblemCommandValidator.cs
using Declaration.Application.Features.Problems.DTOs;
using FluentValidation;

namespace Declaration.Application.Features.Problems.Commands.CreateProblem;

public class CreateProblemCommandValidator : AbstractValidator<CreateProblemDto>
{
    public CreateProblemCommandValidator()
    {
        RuleFor(x => x.NameProb)
            .NotEmpty().WithMessage("Le nom du problème est requis.")
            .MaximumLength(150);
    }
}
