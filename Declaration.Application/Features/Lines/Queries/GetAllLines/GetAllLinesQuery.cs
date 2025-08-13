// Features/Lines/Queries/GetAllLines/GetAllLinesQuery.cs
using Declaration.Application.Features.Lines.DTOs;
using MediatR;

namespace Declaration.Application.Features.Lines.Queries.GetAllLines;

public record GetAllLinesQuery(bool IncludeDisabled = false) : IRequest<List<LineDto>>;

