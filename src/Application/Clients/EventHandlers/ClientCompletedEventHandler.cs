using ERP.Application.Common.EventHandlerResource;
using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Application.Clients.EventHandlers;

public class ClientCompletedEventHandler : INotificationHandler<ClientCompletedEvent>
{
    private readonly ILogger<ClientCompletedEventHandler> logger;

    public ClientCompletedEventHandler(ILogger<ClientCompletedEventHandler> logger)
    {
        this.logger = logger;
    }

    public Task Handle(ClientCompletedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(EventHandlersResource.DomainEvent, notification.GetType().Name);

        return Task.CompletedTask;
    }
}
