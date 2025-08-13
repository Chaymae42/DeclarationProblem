// Queries/GetOpenMaintenanceActions/GetOpenMaintenanceActionsQuery.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetOpenMaintenanceActions;

public record GetOpenMaintenanceActionsQuery() : IRequest<List<MaintenanceActionDto>>;
