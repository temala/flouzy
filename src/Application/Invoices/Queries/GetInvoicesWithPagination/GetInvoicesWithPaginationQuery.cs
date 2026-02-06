using ERP.Application.Common.Models;
using ERP.Application.Invoices.Dto;
using MediatR;

namespace ERP.Application.Invoices.Queries.GetInvoicesWithPagination;

public record GetInvoicesWithPaginationQuery : IRequest<PaginatedList<InvoiceListItemDto>>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public int UserCompanyId { get; init; }
}

// ReSharper disable once UnusedType.Global