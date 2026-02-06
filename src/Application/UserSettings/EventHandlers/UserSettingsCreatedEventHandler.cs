using ERP.Application.Common.EventHandlerResource;
using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.DependencyInjection.UserSettings.EventHandlers;

public class UserSettingsCreatedEventHandler : INotificationHandler<UserSettingsCreatedEvent>
{
    private readonly ILogger<UserSettingsCreatedEventHandler> _logger;

    public UserSettingsCreatedEventHandler(ILogger<UserSettingsCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserSettingsCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(EventHandlersResource.DomainEvent, notification.GetType().Name);

        return Task.CompletedTask;
    }
}
