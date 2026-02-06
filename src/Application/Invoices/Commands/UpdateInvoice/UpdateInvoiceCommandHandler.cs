using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Common.Comparer;

namespace ERP.Application.Invoices.Commands.UpdateInvoice;

public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, InvoiceListItemDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateInvoiceCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InvoiceListItemDto> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Invoices.Include(invoice => invoice.InvoiceLines).Include(invoice => invoice.Client).Include(invoice => invoice.Currency)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.Id, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(Invoice), request.Id);
        }

        if (entity.Client.Id != request.Client.Id)
        {
            var client = await _context.Clients.FirstOrDefaultAsync(client => client.Id == request.Client.Id, cancellationToken);

            if (client == null)
            {
                throw new NotFoundException(nameof(ClientCompany), request.Client.Id);
            }

            entity.Client = client;
        }

        if (entity.Currency.Id != request.Currency.Id)
        {
            entity.Currency = request.Currency;
        }

        entity.Identifier = request.invoiceId;
        entity.DueDate = request.DueDate;

        DeleteExtraInvoiceLinesAsync(request, entity);

        await UpdateInvoiceLines(request, cancellationToken);

        AddNewLines(request, entity);

        entity.Message = request.Message;
        entity.BillingDate = request.BillingDate;
        entity.Status = request.Status;

        await _context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new InvoiceUpdatedEvent(entity));

        return new InvoiceListItemDto()
        {
            Id = entity.Id,
            BillingDate = entity.BillingDate,
            DueDate = entity.DueDate,
            Identifier = entity.Identifier,
            Client = entity.Client,
            Status = entity.Status,
            InvoiceLines = entity.InvoiceLines
        };
    }

    private void AddNewLines(UpdateInvoiceCommand request, Invoice entity)
    {
        entity.InvoiceLines.AddRange(request.InvoiceLines.Where(l => l.Id == 0).Select(l => new InvoiceLine() { ProductId = l.Product.Id, Date = l.Date, Quantity = l.Quantity }));
    }

    private void DeleteExtraInvoiceLinesAsync(UpdateInvoiceCommand request, Invoice entity)
    {
        var linesToRemove = entity.InvoiceLines.Except<InvoiceLine>(request.InvoiceLines.Select(l => new InvoiceLine() { Id = l.Id }), new InvoiceLineComparer()).ToList();
        _context.InvoiceLines.RemoveRange(linesToRemove);
    }

    private async Task UpdateInvoiceLines(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        foreach (var invoiceLine in request.InvoiceLines)
        {
            var lineToUpdate = await _context.InvoiceLines
                .FindAsync(new object[] { invoiceLine.Id }, cancellationToken);

            if (lineToUpdate != null)
            {
                lineToUpdate.Date = invoiceLine.Date;
                lineToUpdate.ProductId = invoiceLine.Product.Id;
                lineToUpdate.Quantity = invoiceLine.Quantity;
            }
        }
    }
}