using ERP.Application.Authorization;
using ERP.Application.Invoices.Resource;
using FluentValidation;

namespace ERP.Application.Invoices.Queries.GetInvoicesWithPagination;

// ReSharper disable once UnusedType.Global
public class GetInvoicesWithPaginationQueryValidator : AbstractValidator<GetInvoicesWithPaginationQuery>
{
    public GetInvoicesWithPaginationQueryValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage("forbidden access");
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage(InvoiceResourceUI.PageNumberValidation);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage(InvoiceResourceUI.PageSizeValidation);
    }
}
