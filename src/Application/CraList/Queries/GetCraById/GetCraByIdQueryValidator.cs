using ERP.Application.Authorization;
using ERP.Application.CraList.Resource;
using FluentValidation;

namespace ERP.Application.CraList.Queries.GetCraById;

// ReSharper disable once UnusedType.Global
public class GetCraByIdQueryValidator : AbstractValidator<GetCraByIdQuery>
{
    public GetCraByIdQueryValidator(CraOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((craId, cancellationToken) => ownershipHandler.IsValid(craId))
            .WithMessage("Forbidden access");
        
        RuleFor(q=>q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(CraListResourceUI.CraReferenceIdValidation);
    }
}