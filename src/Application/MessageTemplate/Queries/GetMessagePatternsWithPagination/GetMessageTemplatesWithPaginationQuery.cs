using ERP.Application.Common.Models;
using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public record GetMessageTemplatesWithPaginationQuery : IRequest<PaginatedList<MessageTemplateDto>>
{
    public int InvoiceId { get; init; }
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}