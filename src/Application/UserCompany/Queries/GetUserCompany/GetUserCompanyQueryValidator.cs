using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.UserCompany.Queries.GetUserCompany;

public class GetUserCompanyQueryValidator: AbstractValidator<GetUserCompanyQuery>
{
    public GetUserCompanyQueryValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");
    }
}