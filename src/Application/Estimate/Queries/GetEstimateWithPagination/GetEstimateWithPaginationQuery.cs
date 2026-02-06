using ERP.Application.Common.Models;
using ERP.Application.Estimate.Dto;
using MediatR;

namespace ERP.Application.Estimate.Queries.GetEstimateWithPagination;

public record GetEstimateWithPaginationQuery : IRequest<PaginatedList<EstimateListItemDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int UserCompanyId { get; set; }
}