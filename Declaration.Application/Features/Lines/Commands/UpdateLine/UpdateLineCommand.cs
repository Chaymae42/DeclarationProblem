// Features/Lines/Commands/UpdateLine/UpdateLineCommand.cs
using Declaration.Application.Features.Lines.DTOs;
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.UpdateLine;

public record UpdateLineCommand(LineDto Dto) : IRequest<bool>;
