using ERP.Application.Common.EventHandlerResource;
using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Application.Estimate.EventHandlers;

public class EstimateCreatedEventHandler : INotificationHandler<EstimateCreatedEvent>
{
    private readonly ILogger<EstimateCreatedEventHandler> _logger;

    public EstimateCreatedEventHandler(ILogger<EstimateCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(EstimateCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(EventHandlersResource.DomainEvent, notification.GetType().Name);

        return Task.CompletedTask;
    }
}
