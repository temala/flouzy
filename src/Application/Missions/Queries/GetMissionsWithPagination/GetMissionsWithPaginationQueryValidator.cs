using ERP.Application.Missions.Resource;
using FluentValidation;

namespace ERP.Application.Missions.Queries.GetMissionsWithPagination;

// ReSharper disable once UnusedType.Global
public class GetMissionsWithPaginationQueryValidator : AbstractValidator<GetMissionsWithPaginationQuery>
{
    public GetMissionsWithPaginationQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage(MissionsResourceUI.PageNumberValidation);

        RuleFor(x => x.PageSize)
            .GreaterThanOrEqualTo(1).WithMessage(MissionsResourceUI.PageSizeValidation);
    }
}
