using ERP.Application.Common.Models;
using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public record GetInvoiceIdPatternsWithPaginationQuery : IRequest<IReadOnlyCollection<InvoiceIdPatternDto>>
{
    public int? ClientId { get; init; }
    public string PatternName { get; init;}
}