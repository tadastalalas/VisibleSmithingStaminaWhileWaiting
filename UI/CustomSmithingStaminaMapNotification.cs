using TaleWorlds.Core;
using TaleWorlds.Localization;
using VisibleSmithingStaminaWhileWaiting.Core;

namespace VisibleSmithingStaminaWhileWaiting.UI;

// Round popup data. Saved with the campaign while the popup is pending (type id in Data\CustomSaveDefiner.cs).
public class CustomSmithingStaminaMapNotification : InformationData
{
    private const string PopupSound = "event:/ui/notification/kingdom_decision";

    public CustomSmithingStaminaMapNotification(TextObject description) : base(description) { }

    public override TextObject TitleText => Texts.NotificationTitle;

    public override string SoundEventPath => PopupSound;
}
