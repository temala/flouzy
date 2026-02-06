using AutoMapper;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Mappings;
using ERP.Application.Common.Models;
using ERP.Application.Invoices.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Invoices.Queries.GetInvoicesByClientId;

// ReSharper disable once UnusedType.Global
public class GetInvoicesByClientIdQueryHandler : IRequestHandler<GetInvoicesByClientIdQuery, PaginatedList<ClientInvoiceListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetInvoicesByClientIdQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<ClientInvoiceListItemDto>> Handle(
     GetInvoicesByClientIdQuery request, CancellationToken cancellationToken)
    {
        var invoices = await _context.Invoices
            .Include(invoice => invoice.Currency)
            .Include(invoice => invoice.InvoiceLines).ThenInclude(line => line.Product)
            .Include(invoice => invoice.Currency)
            .Where(invoice => invoice.Client.Id == request.Id)
            .OrderBy(invoice => invoice.BillingDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return new PaginatedList<ClientInvoiceListItemDto>(invoices.Select(ClientInvoiceListItemMapping.ToDto), invoices.Count,request.PageNumber,request.PageSize);
        
    }

}