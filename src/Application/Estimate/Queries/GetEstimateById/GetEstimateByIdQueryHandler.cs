using ERP.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Estimate.Queries.GetEstimateById;

public class GetEstimateByIdQueryHandler : IRequestHandler<GetEstimateByIdQuery, Domain.Entities.Estimate?>
{
    private readonly IApplicationDbContext context;

    public GetEstimateByIdQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<Domain.Entities.Estimate?> Handle(GetEstimateByIdQuery request, CancellationToken cancellationToken)
    {
        return await context.Estimates
            .Include(estimate => estimate.Client)
            .Include(estimate => estimate.InvoiceLines).ThenInclude(l => l.Product)
            .Include(invoice => invoice.Currency)
            .FirstOrDefaultAsync(estimate => estimate.Id == request.Id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}