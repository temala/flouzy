using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Queries.GetEstimateById;

public class GetEstimateByIdQueryValidator : AbstractValidator<GetEstimateByIdQuery>
{
    public GetEstimateByIdQueryValidator(EstimateOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((id, cancellationToken) => ownershipHandler.IsValid(id))
            .WithMessage("forbidden access");
        
        RuleFor(q => q.Id)
            .GreaterThanOrEqualTo(1);
    }
}