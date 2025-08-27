// src/Core/Declaration.Application/Features/Problems/Queries/GetAllProblems/GetAllProblemsQuery.cs
using Declaration.Application.Features.Problems.DTOs;
using MediatR;

namespace Declaration.Application.Features.Problems.Queries.GetAllProblems;

public record GetAllProblemsQuery(bool IncludeDisabled = false) : IRequest<IReadOnlyList<ProblemDto>>;
