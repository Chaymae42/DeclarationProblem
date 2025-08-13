// src/Core/Declaration.Application/Features/Declarations/Queries/GetDeclaration/GetDeclarationQuery.cs
using Declaration.Application.Features.Declarations.DTOs;
using MediatR;

namespace Declaration.Application.Features.Declarations.Queries.GetDeclaration;

public record GetDeclarationQuery(int Id) : IRequest<DeclarationDto?>;
