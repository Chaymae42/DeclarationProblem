using MediatR;
using Declaration.Application.Features.Lines.DTOs;

namespace Declaration.Application.Features.Lines.Queries.GetLinesWithStatus;

public class GetLinesWithStatusQuery : IRequest<List<LineWithStatusDto>>
{
}
