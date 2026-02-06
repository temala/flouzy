namespace ERP.Domain.Events;

public class ClientCreatedEvent : BaseEvent
{
    public ClientCreatedEvent(ClientCompany item)
    {
        Item = item;
    }

    public ClientCompany Item { get; }
}
