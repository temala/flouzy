using AutoMapper;
using AutoMapper.QueryableExtensions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Mappings;
using ERP.Application.Common.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection.Cras.Queries.GetCrasWithPagination;

namespace ERP.Application.Clients.Queries.GetClientsWithPagination;

public class GetCrasWithPaginationQueryHandler : IRequestHandler<GetCrasWithPaginationQuery, PaginatedList<CraListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _userService;
    private readonly IMapper _mapper;

    public GetCrasWithPaginationQueryHandler(IApplicationDbContext context,ICurrentUserService userService, IMapper mapper)
    {
        _context = context;
        _userService = userService;
        _mapper = mapper;
    }

    public async Task<PaginatedList<CraListItemDto>> Handle(GetCrasWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _context.CraList
            .Where(c=>c.Mission.UserId == _userService.UserId)
            .OrderBy(x => x.Month)
            .ProjectTo<CraListItemDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize);
    }
}