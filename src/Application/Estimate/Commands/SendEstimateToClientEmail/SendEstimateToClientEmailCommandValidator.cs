using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Commands.SendEstimateToClientEmail;
public class SendEstimateToClientEmailCommandValidator : AbstractValidator<SendEstimateToClientEmailCommand>
{
    public SendEstimateToClientEmailCommandValidator(EstimateOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((id, cancellationToken) => ownershipHandler.IsValid(id))
            .WithMessage("forbidden access");
        RuleFor(v => v.Id)
            .GreaterThanOrEqualTo(0);
    }
}