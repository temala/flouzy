using ERP.Application.InvoiceIdPattern.Resource;
using FluentValidation;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public class GetInvoiceIdPatternsWithPaginationQueryValidator : AbstractValidator<GetInvoiceIdPatternsWithPaginationQuery>
{
    public GetInvoiceIdPatternsWithPaginationQueryValidator()
    {
        RuleFor(q => q.ClientId)
            .GreaterThanOrEqualTo(1)
            .WithMessage(InvoiceIdPatternResourceUI.ClientReferenceIdCannotBeLessThanOne);
    }
}