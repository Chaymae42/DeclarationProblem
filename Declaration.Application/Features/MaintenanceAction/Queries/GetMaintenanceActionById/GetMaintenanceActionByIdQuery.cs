// Queries/GetMaintenanceActionById/GetMaintenanceActionByIdQuery.cs
using Declaration.Application.Features.MaintenanceAction.DTOs;
using MediatR;

namespace Declaration.Application.Features.MaintenanceAction.Queries.GetMaintenanceActionById;

public record GetMaintenanceActionByIdQuery(int Id) : IRequest<MaintenanceActionDto?>;
