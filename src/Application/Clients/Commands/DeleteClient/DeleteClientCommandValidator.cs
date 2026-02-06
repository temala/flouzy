using ERP.Application.Authorization;
using ERP.Application.Clients.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Commands.DeleteClient;

public class DeleteClientCommandValidator: AbstractValidator<DeleteClientCommand>
{
    public DeleteClientCommandValidator(ClientOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage(ClientResourceUI.ClientOwnershipValidation);
    }
}