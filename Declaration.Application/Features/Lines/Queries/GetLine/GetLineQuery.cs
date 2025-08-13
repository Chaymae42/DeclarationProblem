// Features/Lines/Queries/GetLine/GetLineQuery.cs
using Declaration.Application.Features.Lines.DTOs;
using MediatR;

namespace Declaration.Application.Features.Lines.Queries.GetLine;

public record GetLineQuery(int Id) : IRequest<LineDto?>;
