using AutoMapper;
using AutoMapper.QueryableExtensions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Mappings;
using ERP.Application.Common.Models;
using MediatR;

namespace ERP.Application.Missions.Queries.GetMissionsWithPagination;

public record GetMissionsWithPaginationQuery : IRequest<PaginatedList<MissionListItemDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int UserCompanyId { get; set; }
}

// ReSharper disable once UnusedType.Global
public class GetMissionsWithPaginationQueryHandler : IRequestHandler<GetMissionsWithPaginationQuery, PaginatedList<MissionListItemDto>>
{
    private readonly ICurrentUserService _userService;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetMissionsWithPaginationQueryHandler(ICurrentUserService userService, IApplicationDbContext context, IMapper mapper)
    {
        _userService = userService;
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<MissionListItemDto>> Handle(GetMissionsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _context.Missions
            .Where(m=>m.UserId == _userService.UserId)
            .OrderBy(x => x.Name)
            .ProjectTo<MissionListItemDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize)
            .ConfigureAwait(false);
    }
}
