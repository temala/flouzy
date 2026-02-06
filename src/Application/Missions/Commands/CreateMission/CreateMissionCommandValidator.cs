using FluentValidation;

namespace Microsoft.Extensions.DependencyInjection.Missions.Commands.CreateMission;

public class CreateMissionCommandValidator: AbstractValidator<CreateMissionCommand>
{
    public CreateMissionCommandValidator()
    {
        RuleFor(v => v.Name)
            .MaximumLength(200)
            .NotEmpty();
        
        RuleFor(v => v.PriceHT)
            .GreaterThan(0)
            .NotEmpty();
        
        RuleFor(v => v.Tva)
            .GreaterThanOrEqualTo(0)
            .NotEmpty();
    }
}