using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Common.Comparer;

namespace ERP.Application.Invoices.Commands.UpdateInvoice;

public class UpdateInvoiceStatusCommandHandler : IRequestHandler<UpdateInvoiceStatusCommand, InvoiceListItemDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateInvoiceStatusCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<InvoiceListItemDto> Handle(UpdateInvoiceStatusCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Invoices.Include(invoice => invoice.InvoiceLines).Include(invoice => invoice.Client).Include(invoice => invoice.Currency)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.Id, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(Invoice), request.Id);
        }

        if (request.Status== InvoiceStatus.Draft)
        {
            throw new ArgumentException($"The reset the invoice status to draft, Invoice id: {request.Id}");
        }
        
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