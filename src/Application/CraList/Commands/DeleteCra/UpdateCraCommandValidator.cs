using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.CraList.Commands.DeleteCra;

public class DeleteCraCommandValidator : AbstractValidator<DeleteCraCommand>
{
    public DeleteCraCommandValidator(CraOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((craId, cancellationToken) => ownershipHandler.IsValid(craId))
            .WithMessage("Forbidden access");
    }
}
