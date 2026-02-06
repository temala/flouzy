using ERP.Application.Authorization;
using ERP.Application.Clients.Resource;
using FluentValidation;

namespace ERP.Application.Clients.Queries.GetClientsWithPagination;

// ReSharper disable once UnusedType.Global
public class GetClientsWithPaginationQueryValidator : AbstractValidator<GetClientsWithPaginationQuery>
{
    public GetClientsWithPaginationQueryValidator(UserCompanyOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.UserCompanyId)
            .MustAsync((userCompanyId, cancellationToken) => ownershipHandler.IsValid(userCompanyId))
            .WithMessage(ClientResourceUI.CompanyOwnershipValidation);
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage(ClientResourceUI.PageNumberValidation);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage(ClientResourceUI.PageSizeValidation);
    }
}
