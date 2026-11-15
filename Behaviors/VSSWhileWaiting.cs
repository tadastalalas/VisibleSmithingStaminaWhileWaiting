using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;
using VisibleSmithingStaminaWhileWaiting.UI;

namespace VisibleSmithingStaminaWhileWaiting.Behaviors;

// VSSW-FEATURE: Party smithing stamina notifications, stamina regeneration while travelling, stop waiting in town when stamina is full | gate: always
// Kept exception: the class name is the save data id (CampaignBehaviorBase.StringId = GetType().Name). Never rename it.
public class VSSWhileWaiting : CampaignBehaviorBase
{
    private const string TownMenuId = "town";
    private const string TownWaitMenuId = "town_wait_menus";
    private const string MiddleScreenNotificationSound = "event:/ui/notification/quest_start";
    // Kept exception: released key without the vssw_ form. Never rename it.
    private const string StaminaWasUsedKey = "_vsswStaminaWasUsed";
    private static readonly HashSet<string> StopMenuIds = [TownMenuId, TownWaitMenuId];

    private readonly List<Hero> _partyHeroes = [];
    private readonly Dictionary<Hero, float> _regenRemainder = [];
    private bool _staminaWasUsed;
    private CraftingCampaignBehavior? _crafting;

    public override void RegisterEvents() => CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);

    // SyncData keys: _vsswStaminaWasUsed
    public override void SyncData(IDataStore dataStore) => dataStore.SyncData(StaminaWasUsedKey, ref _staminaWasUsed);

    private void OnHourlyTick()
    {
        Hero? hero = Hero.MainHero;
        if (hero == null || !IsAbleToRegenerate(hero)) return;
        _crafting ??= Campaign.Current?.GetCampaignBehavior<CraftingCampaignBehavior>();
        if (_crafting == null) return;

        Utilities.FillHeroesInParty(hero, _partyHeroes);
        bool inTown = IsHeroInTown();
        bool inSettlement = hero.CurrentSettlement != null;

        bool usedBefore = AnyStaminaUsed();
        if (usedBefore) _staminaWasUsed = true;

        if (usedBefore && (inSettlement || ModSettings.RegenStaminaWhileTravelling))
            RegenerateParty(inSettlement);

        bool usedAfter = usedBefore && AnyStaminaUsed();

        if (usedAfter && (inTown ? ModSettings.ShowCurrentPartysStaminaPercentWhileInTown : ModSettings.ShowCurrentStaminaPercentWhileTravelling))
            ShowLowestStaminaPercent();

        if (usedAfter || !_staminaWasUsed) return;

        // Full now: consume the flag regardless of display settings so it can never go stale.
        _staminaWasUsed = false;
        _regenRemainder.Clear();
        VsswLog.Debug("Party smithing stamina is full.");

        if (ShouldDisplayNotifications() && (inTown || ModSettings.ShowNotificationsWhileTravelling))
            DisplayNotification(Texts.StaminaReplenished());

        if (inTown && ModSettings.StopWaitingWhenStaminaIsFull)
            StopWaiting();
    }

    private static bool IsAbleToRegenerate(Hero hero) =>
        hero is { PartyBelongedTo: not null, IsDead: false, IsDisabled: false, IsFugitive: false, IsPrisoner: false, IsReleased: false };

    private static bool IsHeroInTown() =>
        Settlement.CurrentSettlement is { IsTown: true, Town: { InRebelliousState: false, IsUnderSiege: false } };

    private bool AnyStaminaUsed()
    {
        for (int i = 0; i < _partyHeroes.Count; i++)
        {
            Hero hero = _partyHeroes[i];
            if (_crafting!.GetHeroCraftingStamina(hero) < _crafting.GetMaxHeroCraftingStamina(hero)) return true;
        }
        return false;
    }

    private void RegenerateParty(bool inSettlement)
    {
        bool useSkill = ModSettings.UseSmithingSkillForStaminaRegen;
        for (int i = 0; i < _partyHeroes.Count; i++)
        {
            Hero hero = _partyHeroes[i];
            int max = _crafting!.GetMaxHeroCraftingStamina(hero);
            int current = _crafting.GetHeroCraftingStamina(hero);
            if (current >= max) { _regenRemainder.Remove(hero); continue; }

            int regen = useSkill ? SkillRegen(hero, inSettlement) : HoursRegen(hero, max);

            if (regen > 0) _crafting.SetHeroCraftingStamina(hero, MathF.Min(max, current + regen));
        }
    }

    private static int SkillRegen(Hero hero, bool inSettlement)
    {
        int target = MathF.Round((float)hero.GetSkillValue(DefaultSkills.Crafting) / ModSettings.StaminaImmersiveRegenDivisor);
        if (!inSettlement) return MathF.Max(1, target);
        // Vanilla adds its own hourly rate while in a settlement; only top up to the immersive target.
        return MathF.Max(0, target - VanillaHourlyRate(hero));
    }

    // Carries the fractional remainder so HoursToFullStaminaRegen is accurate instead of rounded per hour.
    private int HoursRegen(Hero hero, int max)
    {
        _regenRemainder.TryGetValue(hero, out float carry);
        float exact = (float)max / ModSettings.HoursToFullStaminaRegen + carry;
        int whole = (int)exact;
        _regenRemainder[hero] = exact - whole;
        return whole;
    }

    // Mirrors CraftingCampaignBehavior.GetStaminaHourlyRecoveryRate (private in vanilla).
    private static int VanillaHourlyRate(Hero hero)
    {
        int num = Balance.VanillaStaminaRecoveryBase + MathF.Round(hero.GetSkillValue(DefaultSkills.Crafting) * Balance.VanillaStaminaRecoveryPerSmithingSkill);
        if (hero.GetPerkValue(DefaultPerks.Athletics.Stamina))
            num += MathF.Round(num * DefaultPerks.Athletics.Stamina.PrimaryBonus);
        return num;
    }

    private void ShowLowestStaminaPercent()
    {
        int lowest = Balance.FullStaminaPercent;
        for (int i = 0; i < _partyHeroes.Count; i++)
        {
            Hero hero = _partyHeroes[i];
            int percent = _crafting!.GetHeroCraftingStamina(hero) * Balance.FullStaminaPercent / _crafting.GetMaxHeroCraftingStamina(hero);
            if (percent < lowest) lowest = percent;
        }
        InformationManager.DisplayMessage(new InformationMessage(Texts.PartyStaminaPercent(lowest).ToString()));
    }

    private static bool ShouldDisplayNotifications() =>
        ModSettings.ShowMessageInTheLog || ModSettings.ShowMessageOnTheScreen || ModSettings.ShowMessageAsPopUp;

    private static void DisplayNotification(TextObject text)
    {
        if (ModSettings.ShowMessageInTheLog)
            InformationManager.DisplayMessage(new InformationMessage(text.ToString()));
        if (ModSettings.ShowMessageOnTheScreen)
            MBInformationManager.AddQuickInformation(text, Balance.MiddleScreenNotificationExtraTimeMs, null, null, MiddleScreenNotificationSound);
        if (ModSettings.ShowMessageAsPopUp)
            Campaign.Current?.CampaignInformationManager?.NewMapNoticeAdded(new CustomSmithingStaminaMapNotification(text));
    }

    private static void StopWaiting()
    {
        Campaign? campaign = Campaign.Current;
        string? menuId = campaign?.CurrentMenuContext?.GameMenu?.StringId;
        if (menuId == null || !StopMenuIds.Contains(menuId)) return;
        if (menuId == TownWaitMenuId)
        {
            // Same as vanilla's "Stop waiting" option.
            if (PlayerEncounter.Current != null) PlayerEncounter.Current.IsPlayerWaiting = false;
            GameMenu.SwitchToMenu(TownMenuId);
        }
        campaign!.TimeControlMode = CampaignTimeControlMode.Stop;
        VsswLog.Debug("Stopped waiting in town: party smithing stamina is full.");
    }
}
