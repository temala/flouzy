using AutoMapper;
using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Estimate.Queries.GenerateEstimateById;

public class GenerateEstimateByIdQueryHandler : IRequestHandler<GenerateEstimateByIdQuery, FileStreamResult>
{
    private readonly IApplicationDbContext context;
    private readonly IPdfGenerator<InvoiceGenerationDto> pdfGenerator;
    private readonly IMapper mapper;

    public GenerateEstimateByIdQueryHandler(IApplicationDbContext context, IPdfGenerator<InvoiceGenerationDto> pdfGenerator, IMapper mapper)
    {
        this.context = context;
        this.pdfGenerator = pdfGenerator;
        this.mapper = mapper;
    }

    public async Task<FileStreamResult> Handle(GenerateEstimateByIdQuery request, CancellationToken cancellationToken)
    {
        var estimate = await context.Estimates
            .Include(estimate => estimate.Client)
            .Include(estimate => estimate.UserCompany)
            .Include(estimate => estimate.InvoiceLines).ThenInclude(l => l.Product)
            .Include(estimate => estimate.Currency)
            .FirstOrDefaultAsync(estimate => estimate.Id == request.Id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (estimate == null)
        {
            throw new NotFoundException(nameof(Domain.Entities.Estimate), request.Id);
        }

        var generateInvoiceDto = mapper.Map<InvoiceGenerationDto>(estimate) with { IsPreview = true };

        return await pdfGenerator.GeneratePdf(generateInvoiceDto);
    }
}
