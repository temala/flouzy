using ERP.Application.Common.Models;
using ERP.Application.Invoices.Dto;
using MediatR;

namespace ERP.Application.Invoices.Queries.GetInvoicesByClientId;

public record GetInvoicesByClientIdQuery : IRequest<PaginatedList<ClientInvoiceListItemDto>>
{
    public int Id { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
