namespace ERP.Domain.Events;

public class ClientCompletedEvent : BaseEvent
{
    public ClientCompletedEvent(ClientCompany item)
    {
        Item = item;
    }

    public ClientCompany Item { get; }
}
