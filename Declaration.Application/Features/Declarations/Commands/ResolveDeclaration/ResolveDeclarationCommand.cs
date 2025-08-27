using MediatR;

namespace Declaration.Application.Features.Declarations.Commands.ResolveDeclaration
{
    public class ResolveDeclarationCommand : IRequest<bool>
    {
        public int DeclarationId { get; set; }
        public string ResolvedBy { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
    }
}
