using ERP.Application.Authorization;
using ERP.Application.Missions.Commands.DeleteMission;
using FluentValidation;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class DeleteMissionCommandValidator : AbstractValidator<DeleteMissionCommand>
{
    public DeleteMissionCommandValidator(MissionOwnershipHandler ownershipHandler)
    {
        RuleFor(x => x.Id)
            .MustAsync((clientId, cancellationToken) => ownershipHandler.IsValid(clientId))
            .WithMessage("Mission forbidden access");
    }
}
