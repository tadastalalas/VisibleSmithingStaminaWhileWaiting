using TaleWorlds.SaveSystem;
using VisibleSmithingStaminaWhileWaiting.UI;

namespace VisibleSmithingStaminaWhileWaiting.Data;

public class CustomSaveDefiner : SaveableTypeDefiner
{
    // Released ids: append only, never change or reorder.
    private const int SaveBaseId = 130572221;
    private const int MapNotificationTypeId = 1;

    public CustomSaveDefiner() : base(SaveBaseId) { }

    protected override void DefineClassTypes() => AddClassDefinition(typeof(CustomSmithingStaminaMapNotification), MapNotificationTypeId);
}
