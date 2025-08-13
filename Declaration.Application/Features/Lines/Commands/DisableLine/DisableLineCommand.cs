// Application/Features/Lines/Commands/DisableLine/DisableLineCommand.cs
using MediatR;

namespace Declaration.Application.Features.Lines.Commands.DisableLine;

public record DisableLineCommand(int Id) : IRequest<bool>;
