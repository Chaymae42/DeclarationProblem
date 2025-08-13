// src/Core/Declaration.Application/Features/Declarations/Queries/GetDeclarationsByLine/GetDeclarationsByLineQuery.cs
using Declaration.Application.Features.Declarations.DTOs;
using MediatR;
using System;
using System.Collections.Generic;

namespace Declaration.Application.Features.Declarations.Queries.GetAllDeclarations;

public record GetAllDeclarationsQuery() : IRequest<List<DeclarationDto>>;
