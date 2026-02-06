using ERP.Application.Common.EventHandlerResource;
using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Application.InvoiceIdPattern.EventHandlers;
public class InvoiceIdPatternCreatedEventHandler : INotificationHandler<InvoiceIdPatternCreatedEvent>
{
    private readonly ILogger<InvoiceIdPatternCreatedEventHandler> logger;

    public InvoiceIdPatternCreatedEventHandler(ILogger<InvoiceIdPatternCreatedEventHandler> logger)
    {
        this.logger = logger;
    }

    public Task Handle(InvoiceIdPatternCreatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(EventHandlersResource.DomainEvent, notification.GetType().Name);

        return Task.CompletedTask;
    }
}
