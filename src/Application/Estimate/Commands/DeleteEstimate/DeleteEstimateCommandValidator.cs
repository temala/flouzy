using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Commands.DeleteEstimate;
public class DeleteEstimateCommandValidator : AbstractValidator<DeleteEstimateCommand>
{
    public DeleteEstimateCommandValidator(EstimateOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((id, cancellationToken) => ownershipHandler.IsValid(id))
            .WithMessage("forbidden access");
        RuleFor(v => v.Id)
            .GreaterThan(0)
            .NotEmpty();
    }
}