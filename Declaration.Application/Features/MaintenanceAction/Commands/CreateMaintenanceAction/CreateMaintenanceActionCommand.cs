// src/Core/Declaration.Application/Features/MaintenanceAction/Commands/CreateMaintenanceAction/CreateMaintenanceActionCommand.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Commands.CreateMaintenanceAction;

public sealed record CreateMaintenanceActionCommand(CreateMaintenanceActionDto Dto) : IRequest<int>;
