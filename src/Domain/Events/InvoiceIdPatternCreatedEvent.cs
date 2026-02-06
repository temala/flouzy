namespace ERP.Domain.Events;
public class InvoiceIdPatternCreatedEvent : BaseEvent
{
    public InvoiceIdPatternCreatedEvent(InvoiceIdPattern item)
    {
        Item = item;
    }

    public InvoiceIdPattern Item { get; }
}