// Commands/DisableDeclaration/DisableDeclarationCommandHandler.cs
using Azure.Core;
using Declaration.Domain.Interfaces;
using MediatR;
using System.Xml.Linq;

namespace Declaration.Application.Features.Declarations.Commands.DisableDeclaration;

public class DisableDeclarationCommandHandler : IRequestHandler<DisableDeclarationCommand, bool>
{
    private readonly IDeclarationRepository _declarations;

    public DisableDeclarationCommandHandler(IDeclarationRepository declarations)
    {
        _declarations = declarations;
    }

    public async Task<bool> Handle(DisableDeclarationCommand request, CancellationToken ct)
    {
        var entity = await _declarations.GetByIdAsync(request.Id, ct);
        if (entity is null) return false;

        if (!entity.IsDisabled)
        {
            entity.IsDisabled = true;      // soft delete
            await _declarations.UpdateAsync(entity, ct);
}
        return true;
    }
}
