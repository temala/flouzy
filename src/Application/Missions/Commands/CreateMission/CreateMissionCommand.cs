using ERP.Application.Common.Interfaces;
using ERP.Application.Missions.Queries.GetMissionsWithPagination;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;

namespace Microsoft.Extensions.DependencyInjection.Missions.Commands.CreateMission;

public class CreateMissionCommand: IRequest<MissionListItemDto>
{
    public string Name { get; set; }

    public decimal? Tva { get; set; }
    
    public decimal? PriceHT { get; set; }
    
    public ClientCompany Client { get; set; }

    public Currency Currency {  get; set; }
}

public class CreateMissionCommandHandler : IRequestHandler<CreateMissionCommand, MissionListItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _userService;

    public CreateMissionCommandHandler(IApplicationDbContext context, ICurrentUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<MissionListItemDto> Handle(CreateMissionCommand request, CancellationToken cancellationToken)
    {
        var entity = new Mission
        {
            Name = request.Name,
            Tva = request.Tva,
            PriceHT = request.PriceHT,
            ClientId = request.Client.Id,
            CurrencyId = request.Currency.Id,
            UserId = _userService.UserId
        };

        entity.AddDomainEvent(new MissionCreatedEvent(entity));

        _context.Missions.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        return new MissionListItemDto() {Id = entity.Id, Name = entity.Name,Tva = entity.Tva,PriceHT = entity.PriceHT, Client=request.Client,Currency=request.Currency};
    }
}