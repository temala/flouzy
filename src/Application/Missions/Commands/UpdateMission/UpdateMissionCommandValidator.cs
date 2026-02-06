using ERP.Application.Authorization;
using ERP.Application.Missions.Commands.UpdateMission;
using FluentValidation;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class UpdateMissionCommandValidator : AbstractValidator<UpdateMissionCommand>
{
    public UpdateMissionCommandValidator(MissionOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage("Mission forbidden access");
        
        RuleFor(v => v.Name)
            .MaximumLength(200)
            .NotEmpty();
        
        RuleFor(v => v.PriceHT)
            .GreaterThan(0)
            .NotEmpty();
        
        RuleFor(v => v.Tva)
            .GreaterThanOrEqualTo(0);
    }
}
