namespace ERP.Domain.Events;

public class EstimateCreatedEvent : BaseEvent
{
    public EstimateCreatedEvent(Estimate item)
    {
        Item = item;
    }

    public Estimate Item { get; }
}