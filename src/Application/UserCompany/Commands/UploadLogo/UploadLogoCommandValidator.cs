using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.UserCompany.Commands.UploadLogo;

public class UploadLogoCommandValidator: AbstractValidator<UploadLogoCommand>
{
    public UploadLogoCommandValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");
    }
}