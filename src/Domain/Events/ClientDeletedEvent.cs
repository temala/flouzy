namespace ERP.Domain.Events;

public class ClientDeletedEvent : BaseEvent
{
    public ClientDeletedEvent(ClientCompany item)
    {
        Item = item;
    }

    public ClientCompany Item { get; }
}
