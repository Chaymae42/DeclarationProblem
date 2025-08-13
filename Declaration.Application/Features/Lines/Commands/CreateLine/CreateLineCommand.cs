// Features/Lines/Commands/CreateLine/CreateLineCommand.cs
using Declaration.Application.Features.Lines.DTOs;
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.CreateLine;

public record CreateLineCommand(CreateLineDto Dto) : IRequest<int>;
