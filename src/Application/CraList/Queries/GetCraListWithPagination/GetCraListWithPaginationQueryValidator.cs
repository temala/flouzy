using ERP.Application.Authorization;
using ERP.Application.CraList.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Queries.GetClientsWithPagination;

// ReSharper disable once UnusedType.Global
public class GetCrasWithPaginationQueryValidator : AbstractValidator<GetCrasWithPaginationQuery>
{
    public GetCrasWithPaginationQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage(CraListResourceUI.PageNumberValidation);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage(CraListResourceUI.PageSizeValidation);
    }
}
