using ERP.Application.Common.Interfaces;
using ERP.Application.Estimate.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Estimate.Commands.CreateEstimate;

public class CreateEstimateCommandHandler : IRequestHandler<CreateEstimateCommand, EstimateListItemDto>
{
    private readonly IApplicationDbContext context;

    public CreateEstimateCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<EstimateListItemDto> Handle(CreateEstimateCommand request, CancellationToken cancellationToken)
    {
        var userCompany = await context.UserCompany.FirstOrDefaultAsync(c => c.Id == request.UserCompanyId, cancellationToken);

        var entity = new Domain.Entities.Estimate
        {
            Message = request.Message,
            ClientId = request.Client.Id,
            InvoiceLines = request.InvoiceLines.Select(l => new InvoiceLine() { ProductId = l.Product.Id, Date = l.Date, Quantity = l.Quantity }).ToList(),
            UserCompany = userCompany,
            CurrencyId = 1,
            UserCompanyId = request.UserCompanyId
        };


        context.Estimates.Add(entity);

        await context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new EstimateCreatedEvent(entity));

        var result = await context.Estimates.Include(i => i.Client).Include(i => i.InvoiceLines).ThenInclude(l => l.Product).FirstAsync(i => i.Id == entity.Id);

        return new EstimateListItemDto()
        {
            Id = entity.Id,
            TotalTTC = result.GetTotalTTC(),
            Client = result.Client,
            InvoiceLines = result.InvoiceLines.ToList()
        };
    }
}