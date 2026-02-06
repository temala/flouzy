using ERP.Application.Common.EventHandlerResource;
using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Application.InvoiceIdPattern.EventHandlers;
public class MessageTemplateCreatedEventHandler : INotificationHandler<MessagePatternCreatedEvent>
{
    private readonly ILogger<MessageTemplateCreatedEventHandler> logger;

    public MessageTemplateCreatedEventHandler(ILogger<MessageTemplateCreatedEventHandler> logger)
    {
        this.logger = logger;
    }

    public Task Handle(MessagePatternCreatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(EventHandlersResource.DomainEvent, notification.GetType().Name);

        return Task.CompletedTask;
    }
}
