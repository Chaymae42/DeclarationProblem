// Queries/GetAllMaintenanceActions/GetAllMaintenanceActionsQuery.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetAllMaintenanceActions;

public sealed record GetAllMaintenanceActionsQuery() : IRequest<List<MaintenanceActionDto>>;
