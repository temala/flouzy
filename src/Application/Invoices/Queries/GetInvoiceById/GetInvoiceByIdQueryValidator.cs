using ERP.Application.Authorization;
using ERP.Application.Invoices.Resource;
using FluentValidation;

namespace ERP.Application.Invoices.Queries.GetInvoiceById;

// ReSharper disable once UnusedType.Global
public class GetInvoiceByIdQueryValidator : AbstractValidator<GetInvoiceByIdQuery>
{
    public GetInvoiceByIdQueryValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        
        RuleFor(q=>q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(InvoiceResourceUI.InvoiceReferenceIdValidation);
    }
}