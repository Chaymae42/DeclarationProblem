// Commands/UpdateMaintenanceAction/UpdateMaintenanceActionCommand.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Commands.UpdateMaintenanceAction;

public record UpdateMaintenanceActionCommand(UpdateMaintenanceActionDto Dto) : IRequest<bool>;
