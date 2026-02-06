using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.InvoiceIdPatternGenerator;
using ERP.Application.Common.Models;
using ERP.Application.InvoiceIdPattern.Dto;
using ERP.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;

public class GetMessageTemplatesWithPaginationQueryHandler : IRequestHandler<GetMessageTemplatesWithPaginationQuery, PaginatedList<MessageTemplateDto>>
{
    private readonly IApplicationDbContext context;
    private readonly IPatternGenerator messageTemplateGenerator;

    public GetMessageTemplatesWithPaginationQueryHandler(IApplicationDbContext context, MessageTemplateGenerator patternGenerator)
    {
        this.context = context;
        this.messageTemplateGenerator = patternGenerator;
    }

    public async Task<PaginatedList<MessageTemplateDto>> Handle(GetMessageTemplatesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var invoice = await context.Invoices
            .Include(invoice => invoice.Client)
            .FirstOrDefaultAsync(invoice => invoice.Id == request.InvoiceId, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        if (invoice == null)
        {
            throw new NotFoundException(nameof(Invoice), request.InvoiceId);
        }

        var patterns = context.MessageTemplates.Select(
            patternObject => new MessageTemplateDto
            {
                Id = patternObject.Id,
                Label = patternObject.Label,
                Pattern = patternObject.Pattern,
                GeneratedPattern = messageTemplateGenerator.GeneratePattern(
                patternObject.Pattern,
                new MessageTemplateTokenResolverContext(invoice.Identifier,invoice.DueDate,invoice.Client.Name))
            }
            );
        var paginatedList = await PaginatedList<MessageTemplateDto>.CreateAsync(patterns, request.PageNumber, request.PageSize);
        return paginatedList;
    }
}
