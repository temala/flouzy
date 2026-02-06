using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Events;
using MediatR;

namespace ERP.Application.Estimate.Commands.DeleteEstimate;

public class DeleteEstimateCommandHandler : IRequestHandler<DeleteEstimateCommand>
{
    private readonly IApplicationDbContext context;

    public DeleteEstimateCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<Unit> Handle(DeleteEstimateCommand request, CancellationToken cancellationToken)
    {
        var entity = await context.Estimates
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(Estimate), request.Id);
        }

        await context.Estimates.Entry(entity).Collection(i => i.InvoiceLines).LoadAsync(cancellationToken);

        context.InvoiceLines.RemoveRange(entity.InvoiceLines);
        context.Estimates.Remove(entity);

        entity.AddDomainEvent(new EstimateDeletedEvent(entity));

        await context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
