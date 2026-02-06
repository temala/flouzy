using ERP.Application.Authorization;
using ERP.Application.Clients.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class UpdateClientCommandValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientCommandValidator(ClientOwnershipHandler ownershipHandler)
    {
        RuleFor(v => v.Name)
            .MaximumLength(200)
            .NotEmpty();
        
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage(ClientResourceUI.ClientOwnershipValidation);
    }
}
