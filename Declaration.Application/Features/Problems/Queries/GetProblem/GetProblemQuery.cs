// src/Core/Declaration.Application/Features/Problems/Queries/GetProblem/GetProblemQuery.cs
using Declaration.Application.Features.Problems.DTOs;
using MediatR;

namespace Declaration.Application.Features.Problems.Queries.GetProblem;

public record GetProblemQuery(int Id) : IRequest<ProblemDto?>;
