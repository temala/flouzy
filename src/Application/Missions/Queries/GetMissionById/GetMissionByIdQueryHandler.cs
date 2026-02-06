using AutoMapper;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection.Missions.Queries.GetMissionById;

public class GetMissionByIdQueryHandler : IRequestHandler<GetMissionByIdQuery, Mission?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMissionByIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Mission?> Handle(GetMissionByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Missions
            .Include(mission => mission.Currency)
            .Include(mission => mission.Client)
            .FirstOrDefaultAsync(mission => mission.Id == request.Id, cancellationToken)
            .ConfigureAwait(false);
    }
}