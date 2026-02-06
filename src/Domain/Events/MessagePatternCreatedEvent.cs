namespace ERP.Domain.Events;
public class MessagePatternCreatedEvent : BaseEvent
{
    public MessagePatternCreatedEvent(MessageTemplate item)
    {
        Item = item;
    }

    public MessageTemplate Item { get; }
}