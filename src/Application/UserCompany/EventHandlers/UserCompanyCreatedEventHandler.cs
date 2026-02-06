using ERP.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ERP.Application.UserCompany.EventHandlers;

public class UserCompanyCreatedEventHandler : INotificationHandler<UserCompanyCreatedEvent>
{
    private readonly ILogger<UserCompanyCreatedEventHandler> _logger;

    public UserCompanyCreatedEventHandler(ILogger<UserCompanyCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(UserCompanyCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation("ERP Domain Event: {DomainEvent}", notification.GetType().Name);

        return Task.CompletedTask;
    }
}
