using ERP.Application.Authorization;
using ERP.Application.Invoices.Queries.GetInvoiceById;
using ERP.Application.Invoices.Resource;
using FluentValidation;

namespace ERP.Application.Invoices.Queries.GetInvoicesByClientId;

// ReSharper disable once UnusedType.Global
public class GetInvoicesByClientIdQueryValidator : AbstractValidator<GetInvoicesByClientIdQuery>
{
    public GetInvoicesByClientIdQueryValidator(ClientOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage("forbidden access");
        
        RuleFor(q=>q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(InvoiceResourceUI.InvoiceReferenceIdValidation);
    }
}