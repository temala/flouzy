using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Estimate.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Common.Comparer;

namespace ERP.Application.Estimate.Commands.UpdateEstimate;

public class UpdateEstimateCommandHandler : IRequestHandler<UpdateEstimateCommand, EstimateListItemDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateEstimateCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EstimateListItemDto> Handle(UpdateEstimateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Estimates.Include(estimate => estimate.InvoiceLines).Include(estimate => estimate.Client)
            .FirstOrDefaultAsync(estimate => estimate.Id == request.Id, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(Domain.Entities.Estimate), request.Id);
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

        DeleteExtraInvoiceLinesAsync(request, entity);

        await UpdateInvoiceLines(request, cancellationToken);

        AddNewLines(request, entity);

        entity.Message = request.Message;

        await _context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new EstimateUpdatedEvent(entity));

        return new EstimateListItemDto()
        {
            Id = entity.Id,
            Client = entity.Client,
            InvoiceLines = entity.InvoiceLines
        };
    }

    private void AddNewLines(UpdateEstimateCommand request, Domain.Entities.Estimate entity)
    {
        entity.InvoiceLines.AddRange(request.InvoiceLines.Where(l => l.Id == 0).Select(l => new InvoiceLine() { ProductId = l.Product.Id, Date = l.Date, Quantity = l.Quantity }));
    }

    private void DeleteExtraInvoiceLinesAsync(UpdateEstimateCommand request, Domain.Entities.Estimate entity)
    {
        var linesToRemove = entity.InvoiceLines.Except<InvoiceLine>(request.InvoiceLines.Select(l => new InvoiceLine() { Id = l.Id }), new InvoiceLineComparer()).ToList();
        _context.InvoiceLines.RemoveRange(linesToRemove);
    }

    private async Task UpdateInvoiceLines(UpdateEstimateCommand request, CancellationToken cancellationToken)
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