using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapNotificationTypes;
using TaleWorlds.Engine;

namespace VisibleSmithingStaminaWhileWaiting.UI;

public class CustomSmithingStaminaMapNotificationVM : MapNotificationItemBaseVM
{
    // Brush layer name in _Module\GUI\Brushes\CustomSmithingStaminaMapNotification.xml.
    private const string Identifier = "custom_smithing_stamina_map_notification";
    private const string InspectSound = "event:/ui/notification/quest_start";

    public CustomSmithingStaminaMapNotificationVM(CustomSmithingStaminaMapNotification data) : base(data)
    {
        NotificationIdentifier = Identifier;
        _onInspect = () => SoundEvent.PlaySound2D(InspectSound);
    }
}
