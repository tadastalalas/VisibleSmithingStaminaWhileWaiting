using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.Library;

namespace VisibleSmithingStaminaWhileWaiting.UI;

// The row of portraits. IsShown slides the panel in and out (_Module\GUI\Prefabs\VsswStaminaBars.xml).
public class StaminaBarsVM : ViewModel
{
    private MBBindingList<StaminaBarItemVM> _heroes = [];
    private bool _isShown;

    [DataSourceProperty]
    public MBBindingList<StaminaBarItemVM> Heroes
    {
        get => _heroes;
        set
        {
            if (value == _heroes) return;
            _heroes = value;
            OnPropertyChangedWithValue(value, nameof(Heroes));
        }
    }

    [DataSourceProperty]
    public bool IsShown
    {
        get => _isShown;
        set
        {
            if (value == _isShown) return;
            _isShown = value;
            OnPropertyChangedWithValue(value, nameof(IsShown));
        }
    }

    internal void Open(List<Hero> heroes, ICraftingCampaignBehavior crafting)
    {
        FinalizeItems();
        Heroes.Clear();
        for (int i = 0; i < heroes.Count; i++) Heroes.Add(new StaminaBarItemVM(heroes[i], crafting));
        IsShown = Heroes.Count > 0;
    }

    // Every frame while waiting: a full bar slides down and leaves the row, the last ones slide out together with the panel.
    internal void Follow(float dt)
    {
        bool anyLeft = false;
        for (int i = 0; i < Heroes.Count; i++)
        {
            StaminaBarItemVM item = Heroes[i];
            if (item.IsLeaving) continue;
            item.Follow();
            if (item.IsInMainParty && !item.IsFilled) anyLeft = true;
        }

        if (!anyLeft)
        {
            IsShown = false;
            return;
        }

        for (int i = Heroes.Count - 1; i >= 0; i--)
        {
            StaminaBarItemVM item = Heroes[i];
            if (item.IsLeaving) item.TickLeaving(dt);
            else if (!item.IsInMainParty || item.IsFilled) item.IsLeaving = true;
            if (!item.HasLeft) continue;
            Heroes.RemoveAt(i);
            item.OnFinalize();
        }
    }

    // Every frame after the waiting ended. "Stop waiting when stamina is full" ends it in the hour the last hero is full:
    // the bars fill up first, then the panel leaves.
    internal void Leave(float dt)
    {
        bool allRecovered = true;
        bool allFilled = true;
        for (int i = 0; i < Heroes.Count; i++)
        {
            StaminaBarItemVM item = Heroes[i];
            if (item.IsLeaving) continue;
            item.CatchUp(dt);
            allRecovered &= item.IsRecovered;
            allFilled &= item.IsFilled;
        }

        if (!allRecovered || allFilled) IsShown = false;
    }

    public override void OnFinalize()
    {
        base.OnFinalize();
        FinalizeItems();
    }

    private void FinalizeItems()
    {
        for (int i = 0; i < Heroes.Count; i++) Heroes[i].OnFinalize();
    }
}
