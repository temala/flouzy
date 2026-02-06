using ERP.Application.Authorization;
using ERP.Application.Clients.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Commands.CreateClient;

public class CreateClientCommandValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientCommandValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage(ClientResourceUI.CompanyOwnershipValidation);
        
        RuleFor(v => v.Name)
            .MaximumLength(200)
            .NotEmpty();
    }
}
