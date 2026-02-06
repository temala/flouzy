using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Estimate.Commands.CreateEstimate;

public class CreateEstimateCommandValidator : AbstractValidator<CreateEstimateCommand>
{
    public CreateEstimateCommandValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");

        RuleFor(v => v.Client.Id)
            .GreaterThan(0);
    }
}