// Commands/UpdateDeclaration/UpdateDeclarationCommand.cs
using Declaration.Application.Features.Declarations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.UpdateDeclaration;

public record UpdateDeclarationCommand(UpdateDeclarationDto Dto, int Status) : IRequest<bool>;
