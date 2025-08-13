// Commands/DisableDeclaration/DisableDeclarationCommand.cs
using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.DisableDeclaration;

public record DisableDeclarationCommand(int Id) : IRequest<bool>;
