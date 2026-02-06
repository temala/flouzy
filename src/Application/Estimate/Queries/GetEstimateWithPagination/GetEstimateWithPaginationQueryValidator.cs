using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Queries.GetEstimateWithPagination;

public class GetEstimateWithPaginationQueryValidator : AbstractValidator<GetEstimateWithPaginationQuery>
{
    public GetEstimateWithPaginationQueryValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1);
    }
}