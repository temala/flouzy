namespace ERP.Domain.Events;

public class UserSettingsUpdatedEvent : BaseEvent
{
    public UserSettingsUpdatedEvent(UserSettings item)
    {
        Item = item;
    }

    public UserSettings Item { get; }
}