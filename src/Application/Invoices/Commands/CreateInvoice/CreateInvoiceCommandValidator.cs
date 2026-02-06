using ERP.Application.Authorization;
using FluentValidation;

namespace Microsoft.Extensions.DependencyInjection.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommandValidator: AbstractValidator<CreateInvoiceCommand>
{
    public CreateInvoiceCommandValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");
        
        RuleFor(v => v.PatternId)
            .GreaterThan(0);

        RuleFor(v => v.DueDate)
            .GreaterThan(0)
            .NotEmpty();
    }
}