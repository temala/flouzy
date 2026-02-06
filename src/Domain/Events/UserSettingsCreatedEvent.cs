namespace ERP.Domain.Events;

public class UserSettingsCreatedEvent : BaseEvent
{
    public UserSettingsCreatedEvent(UserSettings item)
    {
        Item = item;
    }

    public UserSettings Item { get; }
}