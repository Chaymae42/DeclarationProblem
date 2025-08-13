// src/Core/Declaration.Application/Features/Problems/Commands/DisableProblem/DisableProblemCommand.cs
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.DisableProblem;

public record DisableProblemCommand(int Id) : IRequest<bool>;
