using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using VisibleSmithingStaminaWhileWaiting.Compat;
using VisibleSmithingStaminaWhileWaiting.Core;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;
using VisibleSmithingStaminaWhileWaiting.UI;

namespace VisibleSmithingStaminaWhileWaiting.Behaviors;

// VSSW-FEATURE: Party smithing stamina notifications (only after stamina was really spent), stamina regeneration while travelling, stop waiting in town when stamina is full | gate: always
// Kept exception: the class name is the save data id (CampaignBehaviorBase.StringId = GetType().Name). Never rename it.
public class VSSWhileWaiting : CampaignBehaviorBase
{
    private const string TownMenuId = "town";
    // Towns and castles; villages have their own waiting menu.
    internal const string TownWaitMenuId = "town_wait_menus";
    private const string MiddleScreenNotificationSound = "event:/ui/notification/quest_start";
    // Kept exception: released key without the vssw_ form. Never rename it.
    private const string StaminaWasUsedKey = "_vsswStaminaWasUsed";
    private static readonly HashSet<string> StopMenuIds = [TownMenuId, TownWaitMenuId];

    private readonly List<Hero> _partyHeroes = [];
    private readonly Dictionary<Hero, float> _regenRemainder = [];
    private readonly Dictionary<Hero, int> _lastStamina = [];
    private bool _staminaWasUsed;
    private CraftingCampaignBehavior? _crafting;

    public override void RegisterEvents()
    {
        CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, OnHourlyTick);
        // The town menu comes before the smithy: a hero who joined with little stamina is filled up in time.
        CampaignEvents.GameMenuOpened.AddNonSerializedListener(this, _ => KeepStaminaFull());
        // Vanilla CraftingCampaignBehavior fires each of these right at the stamina cost (refine/smelt after, smith just before).
        CampaignEvents.OnItemsRefinedEvent.AddNonSerializedListener(this, (hero, _) => { if (IsInMainParty(hero)) MarkStaminaUsed("refining"); });
        CampaignEvents.OnEquipmentSmeltedByHeroEvent.AddNonSerializedListener(this, (hero, _) => { if (IsInMainParty(hero)) MarkStaminaUsed("smelting"); });
        // No hero argument; only main party heroes can smith from the crafting screen.
        CampaignEvents.OnNewItemCraftedEvent.AddNonSerializedListener(this, (_, _, _) => MarkStaminaUsed("smithing"));
    }

    // SyncData keys: _vsswStaminaWasUsed
    public override void SyncData(IDataStore dataStore) => dataStore.SyncData(StaminaWasUsedKey, ref _staminaWasUsed);

    // Unlimited smithing stamina: the smithy still refuses heroes with 10 stamina or less, although nothing costs stamina (VsswSmithingModel).
    // Nobody is tired, so nothing is left to notify about.
    internal void KeepStaminaFull()
    {
        Hero? hero = Hero.MainHero;
        if (!ModSettings.UnlimitedSmithingStamina || hero == null) return;
        _crafting ??= Campaign.Current?.GetCampaignBehavior<CraftingCampaignBehavior>();
        if (_crafting == null) return;

        Utilities.FillHeroesInParty(hero, _partyHeroes);
        for (int i = 0; i < _partyHeroes.Count; i++)
            _crafting.SetHeroCraftingStamina(_partyHeroes[i], _crafting.GetMaxHeroCraftingStamina(_partyHeroes[i]));

        _staminaWasUsed = false;
        _regenRemainder.Clear();
        _lastStamina.Clear();
    }

    // For the stamina bars: the most tired party heroes first. Empty when nobody smithed since the party was last full, or nobody is tired enough.
    internal void FillTiredHeroes(List<Hero> buffer)
    {
        buffer.Clear();
        Hero? hero = Hero.MainHero;
        _crafting ??= Campaign.Current?.GetCampaignBehavior<CraftingCampaignBehavior>();
        if (hero == null || _crafting == null) return;

        Utilities.FillHeroesInParty(hero, _partyHeroes);
        CheckStaminaDropped();
        if (!_staminaWasUsed) return;

        for (int i = 0; i < _partyHeroes.Count; i++)
            if (StaminaPercent(_partyHeroes[i]) < Balance.StaminaBarsBelowPercent) buffer.Add(_partyHeroes[i]);

        buffer.Sort((a, b) => StaminaPercent(a).CompareTo(StaminaPercent(b)));
        if (buffer.Count > Balance.StaminaBarsMaxHeroes) buffer.RemoveRange(Balance.StaminaBarsMaxHeroes, buffer.Count - Balance.StaminaBarsMaxHeroes);
    }

    private int StaminaPercent(Hero hero) =>
        _crafting!.GetHeroCraftingStamina(hero) * Balance.FullStaminaPercent / _crafting.GetMaxHeroCraftingStamina(hero);

    private void MarkStaminaUsed(string source)
    {
        if (_staminaWasUsed || ModSettings.UnlimitedSmithingStamina) return;
        _staminaWasUsed = true;
        VsswLog.Debug("Party smithing stamina was used: " + source + ".");
    }

    private void OnHourlyTick()
    {
        if (ModSettings.UnlimitedSmithingStamina)
        {
            KeepStaminaFull();
            return;
        }

        Hero? hero = Hero.MainHero;
        if (hero == null || !IsAbleToRegenerate(hero)) return;
        _crafting ??= Campaign.Current?.GetCampaignBehavior<CraftingCampaignBehavior>();
        if (_crafting == null) return;

        Utilities.FillHeroesInParty(hero, _partyHeroes);
        bool inTown = IsHeroInTown();
        // Serve as Soldier gives the settlement rate in the lord's settlement while the hidden party waits outside it: top up there, as in any settlement.
        bool inSettlement = hero.CurrentSettlement != null || ServeAsSoldierCompat.LordSettlement != null;

        CheckStaminaDropped();

        // A gap can also come from max stamina growing with Smithing skill; only real use sets _staminaWasUsed.
        bool usedBefore = AnyStaminaUsed();

        if (usedBefore && !ModSettings.VanillaStaminaRegenOnly && (inSettlement || ModSettings.RegenStaminaWhileTravelling))
            RegenerateParty(inSettlement);

        RememberStamina();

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

    private static bool IsInMainParty(Hero? hero)
    {
        MobileParty? mainParty = Hero.MainHero?.PartyBelongedTo;
        return hero != null && mainParty != null && hero.PartyBelongedTo == mainParty;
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

    // Backup for stamina spent outside the vanilla events (e.g. by other mods). Only a drop since the last tick counts,
    // so max stamina growing with Smithing skill never does. Vanilla and mod regeneration only raise stamina.
    private void CheckStaminaDropped()
    {
        for (int i = 0; i < _partyHeroes.Count; i++)
        {
            Hero hero = _partyHeroes[i];
            if (_lastStamina.TryGetValue(hero, out int last) && _crafting!.GetHeroCraftingStamina(hero) < last)
            {
                MarkStaminaUsed("drop since last hour");
                return;
            }
        }
    }

    // Only current party heroes are kept, so a companion joining below max never counts as use.
    private void RememberStamina()
    {
        _lastStamina.Clear();
        for (int i = 0; i < _partyHeroes.Count; i++)
        {
            Hero hero = _partyHeroes[i];
            _lastStamina[hero] = _crafting!.GetHeroCraftingStamina(hero);
        }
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
        // Travelling with nothing else regenerating: at least 1.
        int wanted = inSettlement ? target : MathF.Max(1, target);
        // Only top up to the immersive target what the game (or Better Smithing Continued) already gives this hour.
        return MathF.Max(0, wanted - GivenHourlyRate(hero, inSettlement));
    }

    // Vanilla: its rate in any settlement, none while travelling. Better Smithing Continued: its own inside / outside towns rates.
    private static int GivenHourlyRate(Hero hero, bool inSettlement) =>
        BetterSmithingCompat.HourlyRate(hero, inSettlement) ?? (inSettlement ? VanillaHourlyRate(hero) : 0);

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
            int percent = StaminaPercent(_partyHeroes[i]);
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
