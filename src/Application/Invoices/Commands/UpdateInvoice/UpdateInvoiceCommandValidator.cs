using ERP.Application.Authorization;
using ERP.Application.Invoices.Commands.UpdateInvoice;
using ERP.Domain.Entities;
using FluentValidation;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class UpdateInvoiceCommandValidator : AbstractValidator<UpdateInvoiceCommand>
{
    public UpdateInvoiceCommandValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        
        RuleFor(v => v.invoiceId)
            .MaximumLength(200)
            .NotEmpty();
        
        RuleFor(v => v.DueDate)
            .GreaterThan(0)
            .NotEmpty();

        RuleFor(v => v.Status)
            .Equal(InvoiceStatus.Draft);
    }
}
