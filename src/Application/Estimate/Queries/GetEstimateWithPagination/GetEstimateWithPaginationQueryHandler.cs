using AutoMapper;
using AutoMapper.QueryableExtensions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Mappings;
using ERP.Application.Common.Models;
using ERP.Application.Estimate.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Estimate.Queries.GetEstimateWithPagination;

public class GetEstimateWithPaginationQueryHandler : IRequestHandler<GetEstimateWithPaginationQuery, PaginatedList<EstimateListItemDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IMapper mapper;

    public GetEstimateWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<PaginatedList<EstimateListItemDto>> Handle(GetEstimateWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await context.Estimates
            .Where(invoice=>invoice.UserCompanyId == request.UserCompanyId)
            .Include(estimate => estimate.InvoiceLines)
            .ThenInclude(l => l.Product)
            .OrderBy(estimate => estimate.Created)
            .ProjectTo<EstimateListItemDto>(mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize)
            .ConfigureAwait(false);
    }
}
