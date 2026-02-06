using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.UserCompany.Commands.UpdateUserCompany;

public class UpdateUserCompanyCommandValidator: AbstractValidator<UpdateUserCompanyCommand>
{
    public UpdateUserCompanyCommandValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");
    }
}