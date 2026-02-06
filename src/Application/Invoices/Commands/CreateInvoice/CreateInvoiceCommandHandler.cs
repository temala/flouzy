using ERP.Application.Common.Interfaces;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Extensions.DependencyInjection.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceListItemDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IPatternGenerator patternGenerator;

    public CreateInvoiceCommandHandler(IApplicationDbContext context, IdPatternGenerator patternGenerator)
    {
        _context = context;
        this.patternGenerator = patternGenerator;
    }

    public async Task<InvoiceListItemDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var userCompany = await _context.UserCompany.FirstOrDefaultAsync(c => c.Id == request.UserCompanyId, cancellationToken);
        var pattern = await _context.InvoiceIdPatterns.FirstAsync(pattern => pattern.Id == request.PatternId, cancellationToken);

        var entity = new Invoice
        {
            Identifier = patternGenerator.GeneratePattern(
                pattern.Pattern,
                new IdPatternTokenResolverContext(pattern.Counter, request.Client.Id)),
            DueDate = request.DueDate,
            Message = request.Message,
            BillingDate = request.BillingDate,
            ClientId = request.Client.Id,
            InvoiceLines = request.InvoiceLines.Select(l => new InvoiceLine() {ProductId = l.Product.Id, Date = l.Date, Quantity = l.Quantity}).ToList(),
            UserCompany = userCompany,
            IdentifierPattern = pattern,
            CurrencyId = request.Currency.Id,
            UserCompanyId = request.UserCompanyId
        };

        pattern.Counter++;

        _context.Invoices.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new InvoiceCreatedEvent(entity));

        var result = await _context.Invoices.Include(i => i.Client).Include(i => i.InvoiceLines).ThenInclude(l => l.Product).FirstAsync(i => i.Id == entity.Id);

        return new InvoiceListItemDto()
        {
            Id = entity.Id,
            BillingDate = result.BillingDate,
            DueDate = result.DueDate,
            Identifier = result.Identifier,
            TotalTTC = result.GetTotalTTC(),
            Client = result.Client,
            Status = result.Status,
            InvoiceLines = result.InvoiceLines.ToList()
        };
    }
}