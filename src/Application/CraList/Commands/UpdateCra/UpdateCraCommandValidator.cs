using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.CraList.Commands.UpdateCra;

public class UpdateCraCommandValidator : AbstractValidator<UpdateCraCommand>
{
    public UpdateCraCommandValidator(CraOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((craId, cancellationToken) => ownershipHandler.IsValid(craId))
            .WithMessage("Forbidden access");
        
        RuleFor(v => v.Month)
            .GreaterThan(0)
            .LessThan(13);
        
        RuleFor(v => v.Year)
            .GreaterThan(DateTime.Now.Year-10)
            .LessThan(DateTime.Now.Year+10);
    }
}
