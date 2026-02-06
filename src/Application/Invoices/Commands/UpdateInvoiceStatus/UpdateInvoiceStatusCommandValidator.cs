using ERP.Application.Authorization;
using ERP.Application.Invoices.Commands.UpdateInvoice;
using FluentValidation;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class UpdateInvoiceStatusCommandValidator : AbstractValidator<UpdateInvoiceStatusCommand>
{
    public UpdateInvoiceStatusCommandValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        
        RuleFor(v => v.Id)
            .GreaterThan(0)
            .NotEmpty();
    }
}
