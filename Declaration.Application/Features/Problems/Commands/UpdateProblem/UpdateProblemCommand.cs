// src/Core/Declaration.Application/Features/Problems/Commands/UpdateProblem/UpdateProblemCommand.cs
using Declaration.Application.Features.Problems.DTOs;
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.UpdateProblem;

public record UpdateProblemCommand(UpdateProblemDto Dto) : IRequest<bool>;
