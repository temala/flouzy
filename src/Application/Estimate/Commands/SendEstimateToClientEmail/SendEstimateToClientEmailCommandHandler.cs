using System.Collections.ObjectModel;
using AutoMapper;
using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Estimate.Dto;
using ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Estimate.Commands.SendEstimateToClientEmail;
public class SendEstimateToClientEmailCommandHandler : IRequestHandler<SendEstimateToClientEmailCommand, EstimateListItemDto>
{
    private readonly IApplicationDbContext context;
    private readonly IPdfGenerator<InvoiceGenerationDto> pdfGenerator;
    private readonly IEmailService emailService;
    private readonly IMapper mapper;

    public SendEstimateToClientEmailCommandHandler(IApplicationDbContext context, IPdfGenerator<InvoiceGenerationDto> pdfGenerator, IEmailService emailService, IMapper mapper)
    {
        this.context = context;
        this.pdfGenerator = pdfGenerator;
        this.emailService = emailService;
        this.mapper = mapper;
    }

    public async Task<EstimateListItemDto> Handle(SendEstimateToClientEmailCommand request, CancellationToken cancellationToken)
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
            throw new NotFoundException(nameof(Estimate), request.Id);
        }

        if(estimate.PublishDate == null)
        {
            estimate.PublishDate = DateTime.UtcNow;
            await context.SaveChangesAsync(cancellationToken);
        }

        var generateInvoiceDto = mapper.Map<InvoiceGenerationDto>(estimate) with { IsPreview = true };

        var pdf = await pdfGenerator.GeneratePdf(generateInvoiceDto);
        var emailBody = $@"
        <img src='https://localhost:5001/api/invoices/OpenEmail?id={estimate.Id}' width='1' height='1' style='display:none;' />";

        var result = await emailService.SendEmailAsync(estimate.Client.Email!, SendInvoiceToClientEmailCommandHandlerResourceUI.EmailTitle, emailBody, new Collection<FileStreamResult>() { pdf }, true);

        return new EstimateListItemDto()
        {
            Id = estimate.Id,
            TotalTTC = estimate.GetTotalTTC(),
            PublishDate = estimate.PublishDate,
            Client = estimate.Client,
            InvoiceLines = estimate.InvoiceLines.ToList()
        };
    }
}
