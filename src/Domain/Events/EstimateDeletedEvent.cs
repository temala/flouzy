namespace ERP.Domain.Events;
public class EstimateDeletedEvent : BaseEvent
{
    public EstimateDeletedEvent(Estimate item)
    {
        Item = item;
    }

    public Estimate Item { get; }
}
