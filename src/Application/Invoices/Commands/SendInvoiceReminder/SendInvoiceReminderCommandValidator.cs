using ERP.Application.Authorization;
using FluentValidation;

namespace ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
public class SendInvoiceReminderCommandValidator : AbstractValidator<SendInvoiceReminderCommand>
{
    public SendInvoiceReminderCommandValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.InvoiceId)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        RuleFor(v => v.InvoiceId)
            .GreaterThanOrEqualTo(0);
        RuleFor(v => v.Emails.Count())
            .GreaterThan(0);
    }
}
