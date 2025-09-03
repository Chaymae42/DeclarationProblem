using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.UpdateStatus;

public class UpdateDeclarationStatusCommand : IRequest<bool>
{
    public int DeclarationId { get; set; }
    public int Status { get; set; }
    public string? Comment { get; set; }
}
