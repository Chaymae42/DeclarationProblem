// src/Core/Declaration.Application/Features/Declarations/Commands/CreateDeclaration/CreateDeclarationCommand.cs
using Declaration.Application.Features.Declarations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.CreateDeclaration;

public record CreateDeclarationCommand(CreateDeclarationDto Dto) : IRequest<DeclarationDto>;
