using Declaration.Application.Features.Problems.DTOs;
using MediatR;

namespace Declaration.Application.Features.Problems.Commands.CreateProblem;

public record CreateProblemCommand(CreateProblemDto Dto) : IRequest<int>;
