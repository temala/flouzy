using System.Collections.ObjectModel;
using AutoMapper;
using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
public class SendInvoiceToClientEmailCommandHandler : IRequestHandler<SendInvoiceToClientEmailCommand, InvoiceListItemDto>
{
    private readonly IApplicationDbContext context;
    private readonly IPdfGenerator<InvoiceGenerationDto> pdfGenerator;
    private readonly IEmailService emailService;
    private readonly IMapper mapper;

    public SendInvoiceToClientEmailCommandHandler(IApplicationDbContext context, IPdfGenerator<InvoiceGenerationDto> pdfGenerator, IEmailService emailService, IMapper mapper)
    {
        this.context = context;
        this.pdfGenerator = pdfGenerator;
        this.emailService = emailService;
        this.mapper = mapper;
    }

    public async Task<InvoiceListItemDto> Handle(SendInvoiceToClientEmailCommand request, CancellationToken cancellationToken)
    {
        var invoice = await context.Invoices
            .Include(invoice => invoice.Client)
            .Include(invoice => invoice.UserCompany)
            .Include(invoice => invoice.Currency)
            .Include(invoice => invoice.InvoiceLines)
            .ThenInclude(l => l.Product)
            .Include(estimate => estimate.Currency)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.InvoiceId, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (invoice == null)
        {
            throw new NotFoundException(nameof(Invoice), request.InvoiceId);
        }

        var generateInvoiceDto = mapper.Map <InvoiceGenerationDto>(invoice) with { IsPreview = false };

        var pdf = await pdfGenerator.GeneratePdf(generateInvoiceDto);
        var emailBody = request.Message;
        var emailSent = true;
        for (int emailCounter = 0; emailCounter < request.Emails.Count; emailCounter++)
        {
            string email = request.Emails[emailCounter];
            var result = await emailService.SendEmailAsync(email, SendInvoiceToClientEmailCommandHandlerResourceUI.EmailTitle, emailBody, new Collection<FileStreamResult>() { pdf }, true);
            if(!result) emailSent = false;
        }
        if (emailSent && invoice.Status < InvoiceStatus.Sent)
        {
            invoice.Status = InvoiceStatus.Sent;
            await context.SaveChangesAsync(cancellationToken);
            invoice.AddDomainEvent(new InvoiceUpdatedEvent(invoice));
            invoice.PublishDate = DateTime.UtcNow;
        }
        return new InvoiceListItemDto()
        {
            Id = invoice.Id,
            BillingDate = invoice.BillingDate,
            DueDate = invoice.DueDate,
            Identifier = invoice.Identifier,
            TotalTTC = invoice.GetTotalTTC(),
            Client = invoice.Client,
            Status = invoice.Status,
            InvoiceLines = invoice.InvoiceLines.ToList(),
            Currency = invoice.Currency,
        };
    }
}
