using ERP.Application.Authorization;
using ERP.Application.Missions.Resource;
using FluentValidation;

namespace Microsoft.Extensions.DependencyInjection.Missions.Queries.GetMissionById;

// ReSharper disable once UnusedType.Global
public class GetMissionByIdQueryValidator : AbstractValidator<GetMissionByIdQuery>
{
    public GetMissionByIdQueryValidator(MissionOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage("Mission forbidden access");
        
        RuleFor(q=>q.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage(MissionsResourceUI.MissionReferenceIdValidation);
    }
}