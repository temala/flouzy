using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Commands.UpdateEstimate;
public class UpdateEstimateCommandValidator : AbstractValidator<UpdateEstimateCommand>
{
    public UpdateEstimateCommandValidator(EstimateOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((id, cancellationToken) => ownershipHandler.IsValid(id))
            .WithMessage("forbidden access");
        
        RuleFor(v => v.Id)
            .GreaterThan(0);
    }
}
