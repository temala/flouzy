using FluentValidation;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public class GetMessageTemplatesWithPaginationQueryValidator : AbstractValidator<GetMessageTemplatesWithPaginationQuery>
{
    public GetMessageTemplatesWithPaginationQueryValidator()
    {
        RuleFor(v => v.InvoiceId)
            .GreaterThanOrEqualTo(0);
    }
}