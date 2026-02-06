using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Application.Authorization;
using ERP.Application.Invoices.Commands.UpdateInvoice;
using FluentValidation;

namespace ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
public class SendInvoiceToClientEmailCommandValidator : AbstractValidator<SendInvoiceToClientEmailCommand>
{
    public SendInvoiceToClientEmailCommandValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(v => v.InvoiceId)
            .GreaterThanOrEqualTo(0);
        
        RuleFor(x => x.InvoiceId)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
      
        RuleFor(v => v.Emails.Count())
            .GreaterThan(0);
    }
}
