using AutoMapper;
using AutoMapper.QueryableExtensions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Mappings;
using ERP.Application.Common.Models;
using ERP.Application.Invoices.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Invoices.Queries.GetInvoicesWithPagination;

public class GetInvoicesWithPaginationQueryHandler : IRequestHandler<GetInvoicesWithPaginationQuery, PaginatedList<InvoiceListItemDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetInvoicesWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PaginatedList<InvoiceListItemDto>> Handle(GetInvoicesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        return await _context.Invoices
            .Where(invoice=>invoice.UserCompanyId == request.UserCompanyId)   
            .Include(invoice=>invoice.InvoiceLines).ThenInclude(l=>l.Product)
            .OrderBy(invoice => invoice.BillingDate)
            .ProjectTo<InvoiceListItemDto>(_mapper.ConfigurationProvider)
            .PaginatedListAsync(request.PageNumber, request.PageSize)
            .ConfigureAwait(false);
    }
}