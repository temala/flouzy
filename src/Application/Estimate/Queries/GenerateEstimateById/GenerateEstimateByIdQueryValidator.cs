using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Queries.GenerateEstimateById;
public class GenerateEstimateByIdQueryValidator : AbstractValidator<GenerateEstimateByIdQuery>
{
    public GenerateEstimateByIdQueryValidator(EstimateOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((id, cancellationToken) => ownershipHandler.IsValid(id))
            .WithMessage("forbidden access");
        RuleFor(q => q.Id)
            .GreaterThanOrEqualTo(1);
    }
}