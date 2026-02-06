using ERP.Application.CraList.Queries.PrintCraById;
using ERP.Application.Invoices.Resource;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Application.CraList.Queries.PrintCraById;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Application.Authorization;
using ERP.Application.CraList.Queries.PrintCraById;
using FluentValidation;

namespace ERP.Application.Invoices.Queries.PrintInvoiceById;
public class GenerateInvoicePdfByIdQueryValidator : AbstractValidator<GenerateInvoicePdfByIdQuery>
{
    public GenerateInvoicePdfByIdQueryValidator(InvoiceOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((invoiceId, cancellationToken) => ownershipHandler.IsValid(invoiceId))
            .WithMessage("forbidden access");
        RuleFor(q => q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(InvoiceResourceUI.InvoiceReferenceIdValidation);
    }
}