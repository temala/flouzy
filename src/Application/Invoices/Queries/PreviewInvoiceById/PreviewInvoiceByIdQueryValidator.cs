using ERP.Application.Authorization;
using ERP.Application.Invoices.Queries.PrintInvoiceById;
using FluentValidation;

namespace ERP.Application.Invoices.Queries.PreviewInvoiceById;
public class PreviewInvoiceByIdQueryValidator : AbstractValidator<PreviewInvoiceByIdQuery>
{
    public PreviewInvoiceByIdQueryValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        RuleFor(q => q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The client reference Id cannot be less than 1 (One)");
    }
}