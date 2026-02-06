using AutoMapper;
using AutoMapper.QueryableExtensions;
using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Invoices.Queries.PrintInvoiceById;
public class GenerateInvoicePdfByIdQueryHandler : IRequestHandler<GenerateInvoicePdfByIdQuery, FileStreamResult>
{
    private readonly IApplicationDbContext context;
    private readonly IPdfGenerator<InvoiceGenerationDto> pdfGenerator;
    private readonly IMapper mapper;

    public GenerateInvoicePdfByIdQueryHandler(IApplicationDbContext context, IPdfGenerator<InvoiceGenerationDto> pdfGenerator, IMapper mapper)
    {
        this.context = context;
        this.pdfGenerator = pdfGenerator;
        this.mapper = mapper;
    }

    public async Task<FileStreamResult> Handle(GenerateInvoicePdfByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await context.Invoices
            .Include(invoice => invoice.Client)
            .Include(invoice => invoice.InvoiceLines).ThenInclude(l => l.Product)
            .Include(invoice => invoice.UserCompany)
            .Include(invoice => invoice.Currency)
            .ProjectTo<InvoiceGenerationDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.Id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (invoice == null)
        {
            throw new NotFoundException(nameof(Invoice), request.Id);
        }

        var generateInvoiceDto = invoice with { IsPreview = false };

        return await pdfGenerator.GeneratePdf(generateInvoiceDto);
    }
}
