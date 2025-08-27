// Commands/CloseMaintenanceAction/CloseMaintenanceActionCommand.cs
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Commands.CloseMaintenanceAction;

public sealed record CloseMaintenanceActionCommand(int Id, TimeOnly? EndTime = null) : IRequest<bool>;
