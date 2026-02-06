using ERP.Application.Common.Models;
using MediatR;
using Microsoft.Extensions.DependencyInjection.Cras.Queries.GetCrasWithPagination;

namespace ERP.Application.Clients.Queries.GetClientsWithPagination;

public record GetCrasWithPaginationQuery : IRequest<PaginatedList<CraListItemDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}