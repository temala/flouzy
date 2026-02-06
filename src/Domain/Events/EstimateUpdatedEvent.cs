namespace ERP.Domain.Events;
public class EstimateUpdatedEvent : BaseEvent
{
    public EstimateUpdatedEvent(Estimate item)
    {
        Item = item;
    }

    public Estimate Item { get; }
}