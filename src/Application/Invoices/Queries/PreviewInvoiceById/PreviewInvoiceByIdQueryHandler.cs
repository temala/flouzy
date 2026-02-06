using AutoMapper;
using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Application.Invoices.Queries.PrintInvoiceById;
using ERP.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Invoices.Queries.PreviewInvoiceById;
public class PreviewInvoiceByIdQueryHandler : IRequestHandler<PreviewInvoiceByIdQuery, FileStreamResult>
{
    private readonly IApplicationDbContext context;
    private readonly IPdfGenerator<InvoiceGenerationDto> pdfGenerator;
    private readonly IMapper mapper;

    public PreviewInvoiceByIdQueryHandler(IApplicationDbContext context, IPdfGenerator<InvoiceGenerationDto> pdfGenerator, IMapper mapper)
    {
        this.context = context;
        this.pdfGenerator = pdfGenerator;
        this.mapper = mapper;
    }

    public async Task<FileStreamResult> Handle(PreviewInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var invoice = await context.Invoices
            .Include(invoice => invoice.Client)
            .Include(invoice => invoice.UserCompany)
            .Include(invoice => invoice.Currency)
            .Include(invoice => invoice.InvoiceLines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.Id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (invoice == null)
        {
            throw new NotFoundException(nameof(Invoice), request.Id);
        }

        var generateInvoiceDto = mapper.Map<InvoiceGenerationDto>(invoice) with { IsPreview = true };

        return await pdfGenerator.GeneratePdf(generateInvoiceDto);
    }
}
